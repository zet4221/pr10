using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr10
{
    public class ScientificArticle : Literature
    {
        public string Journal { get; set; }

        public ScientificArticle(string title, string author, int year, string journal)
            : base(title, author, year)
        {
            Journal = journal;
        }

        public override string GetInfo()
        {
            return
            $"Научная статья: «{Title}», автор: {Author}, {Year} г.";
        }

        public override void UpdateInfo(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }
    }
}
