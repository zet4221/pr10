using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr10
{
   
    
        public class Novel : Literature
        {
            public string Genre { get; set; }

            public Novel(string title, string author, int year, string genre)
                : base(title, author, year)
            {
                Genre = genre;
            }

        public override string GetInfo()
        {
            return
            $"Роман: «{Title}», автор: {Author}, {Year} г.";
        }

            public override void UpdateInfo(string title, string author, int year)
            {
                Title = title;
                Author = author;
                Year = year;
            }
        }
    
}
