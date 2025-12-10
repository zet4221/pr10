using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr10
{
    public abstract class Literature
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }

        public Literature(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        /// <summary>
        /// Абстрактный метод для получения информации
        /// </summary>
        public abstract string GetInfo();

        /// <summary>
        /// Абстрактный метод для обновления данных
        /// </summary>
        public abstract void UpdateInfo(string title, string author, int year);
    }
}

