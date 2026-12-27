"""Install the native window and pinch bridge into a generated Unity visionOS export."""
import os
from pathlib import Path
import stat
import sys
from tempfile import NamedTemporaryFile

SOURCE = Path(__file__).resolve().parent
PLUGIN = Path("Libraries/com.unity.xr.visionos/Runtime/Plugins/visionos")
HEADER = "// VRK generated window - edit tools/vision-input instead.\n"
HOOK = "            layerRenderer.onSpatialEvent = { eventCollection in\n"
CALL = "                vrkSelection(eventCollection)\n"
TAIL = "\n// VRK generated selection bridge\n"
CONFIG = "       let configuration = UISceneConfiguration(\n"
WINDOW = """        // Keep SwiftUI's configuration for the controls window. Only Unity
        // immersive scenes should forward their lifecycle to the player.
        if connectingSceneSession.role == .windowApplication {
            // Reusing the existing AppSceneDelegate would make SwiftUI wrap itself.
            return UISceneConfiguration(name: nil, sessionRole: connectingSceneSession.role)
        }
"""


def require(condition, message):
    if not condition:
        raise SystemExit("Vision input: " + message)


def replace_file(path, text):
    # Never edit a Unity cache inode in place, including hard-linked exports.
    if path.read_text() == text:
        return
    with NamedTemporaryFile("w", dir=path.parent, encoding="utf-8", delete=False) as f:
        tmp = Path(f.name)
        try:
            f.write(text)
            f.flush()
            os.fchmod(f.fileno(), stat.S_IMODE(path.stat().st_mode))
            tmp.replace(path)
        finally:
            tmp.unlink(missing_ok=True)


def install(export):
    pbx = (export / "Unity-VisionOS.xcodeproj/project.pbxproj").read_text()
    folder = export / PLUGIN
    main = folder / "UnityMetalMainApp.swift"
    compositor = folder / "UnityCompositorSpace.swift"
    delegate = folder / "SwiftTrampoline/UnitySwiftUIAppDelegate.swift"
    for path in (main, compositor, delegate):
        require(path.is_file() and path.resolve() == path, f"not a regular export file: {path}")
        require(path.name + " in Sources" in pbx, f"not in Sources: {path.name}")

    app = main.read_text()
    require(app.startswith(HEADER) or (
        "struct UnityMetalMain: App" in app and "unityVisionOSCompositorSpace" in app
        and "WindowGroup" not in app and app.count("@main") == 1), "unexpected Unity app")
    app = HEADER + (SOURCE / "VRKApp.swift").read_text().rstrip() + "\n\n" + (SOURCE / "VRKPanel.swift").read_text()
    app += "\n" + (SOURCE / "VRKMenu.swift").read_text()
    require(app.count("@main") == 1 and "struct VRKPanel:" in app, "invalid window template")

    space = compositor.read_text().partition(TAIL)[0]
    require(space.count(HOOK) == 1, "unknown spatial event callback")
    space = space.replace(HOOK + CALL, HOOK)
    require("vrkSelection(" not in space, "unexpected spatial event hook")
    space = space.replace(HOOK, HOOK + CALL).rstrip() + "\n" + TAIL + (SOURCE / "VRKSelection.swift").read_text()
    require(space.count("func vrkSelection(") == 1, "missing spatial selection handler")

    previous = WINDOW[:WINDOW.index("            // Reusing")] + "            return connectingSceneSession.configuration\n        }\n"
    lifecycle = delegate.read_text().replace(previous + CONFIG, CONFIG).replace(WINDOW + CONFIG, CONFIG)
    require(lifecycle.count(CONFIG) == 1 and "configuration.delegateClass = UnitySwiftUISceneDelegate.self" in lifecycle
            and ".windowApplication" not in lifecycle, "unknown scene delegate")
    lifecycle = lifecycle.replace(CONFIG, WINDOW + CONFIG)

    for path, content in ((main, app), (compositor, space), (delegate, lifecycle)):
        replace_file(path, content)
    print("VRK_SPATIAL_EXPORT window=1 selection=1 delegate=1")


if __name__ == "__main__":
    require(len(sys.argv) == 2, "expected one exported Xcode directory")
    install(Path(sys.argv[1]).resolve(strict=True))
