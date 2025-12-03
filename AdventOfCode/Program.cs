using AdventOfCode.Days;
using AdventUtils.Interface;

namespace AdventOfCode;

class Program
{
	static void Main(string[] args)
	{
		IDay day = new Day02();
		Console.WriteLine(day.GetPartOne());
		Console.WriteLine(day.GetPartTwo());
		
	}
}