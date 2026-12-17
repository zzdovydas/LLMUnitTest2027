using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_488
{
    public void AddingProblemsToEachPage(List<List<int>> pagesWithProblems, int max_problems_per_page, int[] problems_per_chapter)
            {
                for (int chapterNumber = 0; chapterNumber < problems_per_chapter.Length; chapterNumber++)
                {
                    int _num = 1;
                    int _iteration = _num;
                    List<int> _problems = new List<int>();
    
                    while (_num <= problems_per_chapter[chapterNumber])
                    {
                        _problems.Add(_num);
    
                        if (_iteration == max_problems_per_page)
                        {
                            pagesWithProblems.Add(_problems);
                            _num++;
                            _iteration = 1;
                            _problems = new List<int>();
                            continue;
                        }
    
                        _num++;
                        _iteration++;
                    }
    
                    if (_problems.Count == 0)
                    {
                        continue;
                    }
                    else
                    {
                        pagesWithProblems.Add(_problems);
                    }
                }
            }
}