using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Székek_Termekben
{
    public class FileManager
    {
        public static Room ReadRoom(string filename)
        {
			try
			{
                List<Chair> chairs = new();
                Room oneRoom = new();
                foreach (string line in File.ReadAllLines(filename, Encoding.UTF8))
                {
                    string[] temp = line.Split(';', ':');
                    if(temp.Length == 4)
                    {
                        oneRoom.Capacity = int.Parse(temp[1].Trim());
                        oneRoom.Name = temp[3].Trim();
                    }
                    else if(temp.Length == 3)
                    {
                        oneRoom.Chairs.Add(new Chair(temp));
                    }
                }
                return oneRoom;
			}
			catch (Exception error)
			{
                Console.WriteLine(error);
                return null;
				
			}
        }
    }
}
