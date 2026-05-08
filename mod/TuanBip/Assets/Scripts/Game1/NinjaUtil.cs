namespace Game1
{
    using System;
    using System.Numerics;

    public class NinjaUtil
    {
        public static void onLoadMapComplete()
        {
            GameCanvas.endDlg();
        }

        public void onLoading()
        {
            GameCanvas.startWaitDlg(mResources.downloading_data);
        }

        public static int randomNumber(int max)
        {
            MyRandom myRandom = new MyRandom();
            return myRandom.nextInt(max);
        }

        public static sbyte[] readByteArray(Message msg)
        {
            try
            {
                int num = msg.reader().readInt();
                sbyte[] data = new sbyte[num];
                msg.reader().read(ref data);
                return data;
            }
            catch (Exception)
            {
            }
            return null;
        }

        public static sbyte[] readByteArray(myReader dos)
        {
            try
            {
                int num = dos.readInt();
                sbyte[] data = new sbyte[num];
                dos.read(ref data);
                return data;
            }
            catch (Exception)
            {
                Cout.LogError("LOI DOC readByteArray dos  NINJAUTIL");
            }
            return null;
        }

        public static string replace(string text, string regex, string replacement)
        {
            return text.Replace(regex, replacement);
        }

        public static string numberTostring(string number)
        {
            string text = string.Empty;
            string text2 = string.Empty;
            if (number.Equals(string.Empty))
            {
                return text;
            }
            if (number[0] == '-')
            {
                text2 = "-";
                number = number.Substring(1);
            }
            for (int num = number.Length - 1; num >= 0; num--)
            {
                text = (((number.Length - 1 - num) % 3 != 0 || number.Length - 1 - num <= 0) ? (number[num] + text) : (number[num] + "." + text));
            }
            return text2 + text;
        }

        public static string getDate(int second)
        {
            long num = (long)second * 1000L;
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Add(new TimeSpan(num * 10000)).ToUniversalTime();
            int hour = dateTime.Hour;
            int minute = dateTime.Minute;
            int day = dateTime.Day;
            int month = dateTime.Month;
            int year = dateTime.Year;
            return day + "/" + month + "/" + year + " " + hour + "h";
        }

        public static string getDate2(long second)
        {
            long num = second + 25200000;
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).Add(new TimeSpan(num * 10000)).ToUniversalTime();
            int hour = dateTime.Hour;
            int minute = dateTime.Minute;
            return hour + "h" + minute + "m";
        }

        public static string getTime(int timeRemainS)
        {
            int num = 0;
            if (timeRemainS > 60)
            {
                num = timeRemainS / 60;
                timeRemainS %= 60;
            }
            int num2 = 0;
            if (num > 60)
            {
                num2 = num / 60;
                num %= 60;
            }
            int num3 = 0;
            if (num2 > 24)
            {
                num3 = num2 / 24;
                num2 %= 24;
            }
            string empty = string.Empty;
            if (num3 > 0)
            {
                empty += num3;
                empty += "d";
                return empty + num2 + "h";
            }
            if (num2 > 0)
            {
                empty += num2;
                empty += "h";
                return empty + num + "'";
            }
            empty = ((num <= 9) ? (empty + "0" + num) : (empty + num));
            empty += ":";
            if (timeRemainS > 9)
            {
                return empty + timeRemainS;
            }
            return empty + "0" + timeRemainS;
        }

        public static string getMoneys(double m)
        {
            BigInteger integerPart = (BigInteger)m;

            return integerPart.ToString("#,##0");
        }

        public static string NumberText(double m)
        {
            string text = string.Empty;

            if (m <= 99_999_999_999D)
            {
                BigInteger num = (BigInteger)m;
                while (num >= 1000)
                {
                    BigInteger num2 = num % 1000;
                    text = num2.ToString("D3") + text;
                    if (num >= 1000) text = "." + text;
                    num /= 1000;
                }
                text = num + text;
                return text;
            }
            else if(m > 99_999_999_999D && m < 99_999_999_999_999_999_999_999_999_999_999_999_999D)
            {
                string[] suffixes = { "", " K", " Tr", " Tỷ",
                    " K.Tỷ", " Tr.Tỷ", " Tỷ.Tỷ",
                    " K.Tỷ Tỷ", " Tr.Tỷ.Tỷ", " Tỷ.Tỷ.Tỷ",
                    " K.Tỷ.Tỷ.Tỷ", " Tr.Tỷ.Tỷ.Tỷ", " Tỷ.Tỷ.Tỷ.Tỷ" };
                int suffixIndex = 0;
                double formattedNumber = m;

                while (formattedNumber >= 1000 && suffixIndex < suffixes.Length - 1)
                {
                    formattedNumber /= 1000;
                    suffixIndex++;
                }

                // Định dạng số với 3 chữ số thập phân, dùng dấu phẩy
                string formattedString = formattedNumber.ToString("N2").Replace(".", ",");
                // Loại bỏ ,0 nếu phần thập phân là 0
                if (formattedString.EndsWith(",00"))
                {
                    formattedString = formattedString.Substring(0, formattedString.Length - 1);
                }

                return formattedString + suffixes[suffixIndex];
            }
            else  // Nếu số siêu lớn
            {
                int exponent = 0;
                double value = m;
                while (value >= 10)
                {
                    value /= 10;
                    exponent++;
                }

                string baseValue = value.ToString("N2").Replace(".", ",");

                if (baseValue.EndsWith(",00"))
                {
                    baseValue = baseValue.Substring(0, baseValue.Length - 3);
                }

                return $"{baseValue} x10^{exponent}";
            }
        }

        public static string getTimeAgo(int timeRemainS)
        {
            int num = 0;
            if (timeRemainS > 60)
            {
                num = timeRemainS / 60;
                timeRemainS %= 60;
            }
            int num2 = 0;
            if (num > 60)
            {
                num2 = num / 60;
                num %= 60;
            }
            int num3 = 0;
            if (num2 > 24)
            {
                num3 = num2 / 24;
                num2 %= 24;
            }
            string empty = string.Empty;
            if (num3 > 0)
            {
                empty += num3;
                empty += "d";
                return empty + num2 + "h";
            }
            if (num2 > 0)
            {
                empty += num2;
                empty += "h";
                return empty + num + "'";
            }
            if (num == 0)
            {
                num = 1;
            }
            empty += num;
            return empty + "ph";
        }

        public static string[] split(string original, string separator)
        {
            MyVector myVector = new MyVector();
            for (int num = original.IndexOf(separator); num >= 0; num = original.IndexOf(separator))
            {
                myVector.addElement(original.Substring(0, num));
                original = original.Substring(num + separator.Length);
            }
            myVector.addElement(original);
            string[] array = new string[myVector.size()];
            if (myVector.size() > 0)
            {
                for (int i = 0; i < myVector.size(); i++)
                {
                    array[i] = (string)myVector.elementAt(i);
                }
            }
            return array;
        }
    }
}