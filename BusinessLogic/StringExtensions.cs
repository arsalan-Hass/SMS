using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public static class StringExtensions
    {
        public static bool CustomContains(this List<string> strs, String substring,
                                      StringComparison comp)
        {
            bool isContains = false;

            foreach (var str in strs)
            {
                if (substring == null)
                    throw new ArgumentNullException("substring",
                                                 "substring cannot be null.");
                else if (!Enum.IsDefined(typeof(StringComparison), comp))
                    throw new ArgumentException("comp is not a member of StringComparison",
                                             "comp");

                isContains = substring.IndexOf(str, comp) >= 0;
                if(isContains == true)
                break;
                //return isContains == true;
             
            }

            return isContains;
        }
    }
}
