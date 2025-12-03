using AdventUtils.Generic;
using AdventUtils.Interface;

namespace AdventOfCode.Days;

public class Day02 : GenericDay, IDay
{
	private readonly List<(long first, long last)> _ranges;

	public Day02() : base(2)
	{
		_ranges = inputList[0].Split(",")
							 .Select(range => range.Split("-"))
							 .Select(numbers => (long.Parse(numbers[0]), long.Parse(numbers[1])))
							 .ToList();
	}

	public string GetPartOne()
	{
		long answer = 0;
		foreach (var range in _ranges)
		{
			string firstString = range.first.ToString();
			string lastString = range.last.ToString();
			if (lastString.Length == firstString.Length && lastString.Length %2 != 0) continue;
			for (int len = firstString.Length; len <= lastString.Length; len++)
			{
				int errors = 0;
				if (len % 2 != 0) continue;
				int  half           = len / 2;
				int  firstPartIndex = half - 1;
				long firstPart      = (long)(range.first / Math.Pow(10, half)) * (long)Math.Pow(10, half) ;
				if (len > firstString.Length) firstPart = (long)Math.Pow(10, (half * 2)-1);
				long limit          = (long)Math.Pow(10, (half*2));
				while (firstPart < limit && firstPart <= range.last)
				{
					long completeNumber = firstPart + firstPart / (long)Math.Pow(10, half);
					if (range.first > completeNumber || completeNumber > range.last)
					{
						errors++;
					}
					else
					{
						answer +=  completeNumber;
					}
					firstPart += (long)Math.Pow(10, half);
				}
			} 
		}
		return answer.ToString();
	}


	public string GetPartTwo()
	{
		return "";
	}
}