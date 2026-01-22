using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace queue_zad7
{
    public class Documents
    {
		private string name;
		public string Name
		{
			get { return name; }
			set { name = value; }
		}

		private int pages;
		public int Pages
		{
			get { return pages; }
			set { pages = value; }
		}

        public Documents(string n, int p)
        {
            Name = n;
			Pages = p;
        }
    }
}
