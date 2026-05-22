using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KisGepJarmuOOP
{

	internal class Robogo : Jarmu , IKisGepJarmu
	{
		private int maxSebesseg;
		public Robogo(int aktualisSebesseg, string rendszam, int maxSebesseg) : base(aktualisSebesseg, rendszam)
		{
			this.maxSebesseg = maxSebesseg;
		}

		public override bool GyorshajtottE(int sebessegkorlat)
		{
			if (this.aktualisSebesseg > sebessegkorlat)
			{
				return true;
			}
			else return false;
		}

		public bool HaladhatItt(int sebesseg)
		{
			if (this.maxSebesseg > sebesseg)
			{
				return false;
			}
			else return true;
		}

		public override string ToString()
		{
			return $"Robogó" + base.ToString();
		}


	}
}
