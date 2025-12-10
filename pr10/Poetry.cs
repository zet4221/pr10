using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr10
{
    public class Poetry : Literature
    {
        public int PoemCount { get; set; }

        public Poetry(string title, string author, int year, int poemCount)
            : base(title, author, year)
        {
            PoemCount = poemCount;
        }

        public override string GetInfo()
        {
        return$"Поэзия: «{Title}», автор: {Author}, {Year} г.";
        }

        public override void UpdateInfo(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }
    }
}
