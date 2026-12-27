Shader "DynamicShadowProjector/Projector/Dynamic/Shadow Without Falloff" {
Properties {
 _ClipScale ("Near Clip Sharpness", Float) = 100.000000
 _Alpha ("Shadow Darkness", Range(0.000000,1.000000)) = 1.000000
 _Ambient ("Ambient", Range(0.000000,1.000000)) = 0.300000
 _Offset ("Offset", Range(-1.000000,-10.000000)) = -1.000000
}
SubShader { 
 Tags { "QUEUE"="Transparent-1" }
 UsePass "DynamicShadowProjector/Projector/Shadow Without Falloff/PASS"
}
}