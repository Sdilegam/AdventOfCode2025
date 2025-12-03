using AdventUtils.Generic;
using AdventUtils.Interface;

namespace AdventOfCode.Days;

public class Day01 : GenericDay, IDay
{
	private readonly List<(int dir, int distance)> _instructions;
	private          int                           _dialPosition;

	public Day01() : base(1)
	{
		_instructions = inputList.Select(line => (line[0] == 'R' ? 1 : -1, int.Parse(line[1..]))).ToList();
	}

	private int DialPosition
	{
		get => _dialPosition;
		set => _dialPosition = value % 100 < 0 ? (value % 100 + 100) : value % 100;
	}

	public string GetPartOne()
	{
		_dialPosition = 50;
		int password = 0;
		foreach (var instruction in _instructions)
		{
			int distance = instruction.distance * instruction.dir;
			DialPosition += distance;
			if (DialPosition == 0) password++;
		}

		return password.ToString();
	}


	public string GetPartTwo()
	{
		_dialPosition = 50;
		int password = 0;
		foreach (var instruction in _instructions)
		{
			int distance = instruction.distance * instruction.dir;
			int result   = DialPosition + distance;
			if (result > 99) password += Math.Abs(result / 100);
			if (0      >= result) password += (DialPosition == 0 ? 0 : 1) + Math.Abs(result / 100);
			DialPosition = result;
		}

		return password.ToString();
	}
}