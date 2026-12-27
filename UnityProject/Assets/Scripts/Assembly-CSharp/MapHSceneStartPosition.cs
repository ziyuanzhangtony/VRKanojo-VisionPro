using System;
using System.Collections.Generic;
using UnityEngine;

public class MapHSceneStartPosition : MonoBehaviour
{
	[Flags]
	public enum StartKind
	{
		yuka = 1,
		tatu = 2,
		isu = 4,
		sofa = 8,
		wall = 0x10,
		desk = 0x20,
		whip = 0x40,
		mokuba = 0x80,
		onani = 0x100,
		girochin = 0x200,
		te_on_chair = 0x400,
		te_on_desk = 0x800,
		te_on_wall = 0x1000
	}

	public enum ChairKind
	{
		chair = 0,
		sofa = 1,
		both = 2
	}

	[Serializable]
	public class Position
	{
		[Label("コメント")]
		public string name;

		[Label("オブジェクト")]
		public GameObject obj;

		[EnumFlags2("スタート位置", 4)]
		public StartKind startkind;

		[Label("椅子の種類")]
		[Space(50f)]
		public ChairKind chairkind;
	}

	public List<Position> lstFloor;

	public List<Position> lstChair;

	public List<Position> lstWall;

	public List<Position> lstDesk;

	public List<Position> lstWhip;

	public List<Position> lstRockingHorse;

	public List<Position> lstMasturbation;

	public List<Position> lstGuillotine;

	public List<Position> lstHandsOnChair;

	public List<Position> lstHandsOnDesk;

	public List<Position> lstHandsOnWall;

	private List<List<Position>> lstPos = new List<List<Position>>();

	public List<List<Position>> GetList()
	{
		return lstPos;
	}

	public List<Position> GetList(int _position)
	{
		if (lstPos.Count <= _position)
		{
			return new List<Position>();
		}
		return lstPos[_position];
	}

	private void Awake()
	{
		lstPos.Add(lstFloor);
		lstPos.Add(lstChair);
		lstPos.Add(lstWall);
		lstPos.Add(lstDesk);
		lstPos.Add(lstWhip);
		lstPos.Add(lstRockingHorse);
		lstPos.Add(lstMasturbation);
		lstPos.Add(lstGuillotine);
		lstPos.Add(lstHandsOnChair);
		lstPos.Add(lstHandsOnDesk);
		lstPos.Add(lstHandsOnWall);
	}
}
