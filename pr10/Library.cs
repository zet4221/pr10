using System.Collections.Generic;

namespace pr10
{
    public class Library
    {
        private List<Literature> _items = new List<Literature>();

        public int Count => _items.Count;

        public Literature GetLiterature(int index)
        {
          return index >= 0 && index < _items.Count ? _items[index] : null;      
        }

        public void Add(Literature item)
        {
            _items.Add(item);
            }
        public bool Remove(Literature item)
        {
            return _items.Remove(item);
        }

        public int FindIndex(Literature item)
        {
        return  _items.IndexOf(item);
        }
        public bool UpdateAt(int index, string title, string author, int year)
        {
            if (index >= 0 && index < _items.Count)
            {
                _items[index].UpdateInfo(title, author, year);
                return true;
            }
            return false;
        }
    }
}