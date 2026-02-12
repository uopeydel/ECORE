using CommonLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginServer.Packets
{
	public class CharacterDelete
	{
		public byte chara_slot;
		public string delete_keyword;

		public CharacterDelete(byte[] data)
		{
			int offset = 0;
			byte temp_length;

			chara_slot = data[offset++];
			delete_keyword = data.ToTSTR(out temp_length, offset);
		}
	}
}
