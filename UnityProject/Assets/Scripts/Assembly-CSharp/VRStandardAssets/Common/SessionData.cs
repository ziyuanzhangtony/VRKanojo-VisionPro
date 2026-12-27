using UnityEngine;

namespace VRStandardAssets.Common
{
	public static class SessionData
	{
		public enum GameType
		{
			FLYER = 0,
			SHOOTER180 = 1,
			SHOOTER360 = 2
		}

		private const string k_FlyerData = "flyerData";

		private const string k_Shooter180 = "shooter180Data";

		private const string k_Shooter360 = "shooter360Data";

		private static int s_HighScore;

		private static int s_Score;

		private static string s_CurrentGame;

		public static int HighScore
		{
			get
			{
				return s_HighScore;
			}
		}

		public static int Score
		{
			get
			{
				return s_Score;
			}
		}

		public static void SetGameType(GameType gameType)
		{
			switch (gameType)
			{
			case GameType.FLYER:
				s_CurrentGame = "flyerData";
				break;
			case GameType.SHOOTER180:
				s_CurrentGame = "shooter180Data";
				break;
			case GameType.SHOOTER360:
				s_CurrentGame = "shooter360Data";
				break;
			default:
				Debug.LogError("Invalid GameType");
				break;
			}
			Restart();
		}

		public static void Restart()
		{
			s_Score = 0;
			s_HighScore = GetHighScore();
		}

		public static void AddScore(int score)
		{
			s_Score += score;
			CheckHighScore();
		}

		public static int GetHighScore()
		{
			return PlayerPrefs.GetInt(s_CurrentGame, 0);
		}

		private static void CheckHighScore()
		{
			if (s_Score > s_HighScore)
			{
				SetHighScore();
			}
		}

		private static void SetHighScore()
		{
			if (string.IsNullOrEmpty(s_CurrentGame))
			{
				Debug.LogError("m_CurrentGame not set");
			}
			s_HighScore = s_Score;
			PlayerPrefs.SetInt(s_CurrentGame, s_Score);
			PlayerPrefs.Save();
		}
	}
}
