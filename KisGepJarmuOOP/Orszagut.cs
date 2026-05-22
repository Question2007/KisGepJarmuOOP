using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KisGepJarmuOOP
{
	internal class Orszagut
	{
		private List<Jarmu> jarmuvek;

		public Orszagut(List<Jarmu> jarmuvek)
		{
			this.jarmuvek = new List<Jarmu>();
		}

		public void jarmuvekJonnek(string fajlEleres)
		{
			StreamReader sr = new StreamReader(fajlEleres);
			while (!sr.EndOfStream)
			{
				string[] sor = sr.ReadLine().Split(";");
				if (sor[0].Equals("robogo")) { 
					jarmuvek.Add(new Robogo(int.Parse(sor[2]), sor[1], int.Parse(sor[3])));
				}
				else if (sor[0].Equals("audi"))
				{
					jarmuvek.Add(new AudiS8(int.Parse(sor[2]), sor[1], Convert.ToBoolean(sor[3])));
				}
			}
			sr.Close();

		}

		public void kiketMertunkbe(string fajleleres) {
			using (StreamWriter sw = new StreamWriter("buntetes.txt"))
			{
				foreach (var item in jarmuvek)
				{
					sw.WriteLine(item);
				}
			}

		}
	}
}
