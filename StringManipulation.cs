using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1__ADV
{
    internal static class StringManipulation
    {
        public static int FirstNonRepeatedChar(string s)
        {
            Dictionary<char, int> dic = new Dictionary<char, int>();
            foreach (char c in s)
            {
                if (!dic.ContainsKey(c))
                {
                    dic.Add(c, 1);
                }
                else
                {
                    dic[c] += 1;
                }
            }
            char character = '*';
            foreach (char c in dic.Keys)
            {
                if (dic[c] == 1)
                {
                    character = c;
                    break;
                }
            } 
            return s.IndexOf(character);
        }
    }
}
