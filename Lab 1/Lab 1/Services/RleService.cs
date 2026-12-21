using System;
using System.Text;

namespace GeneticSearch.Services
{
    public class RleService : IRleService
    {
        public string Decode(string encoded)
        {
            if (string.IsNullOrEmpty(encoded)) return string.Empty;

            var sb = new StringBuilder();
            for (int i = 0; i < encoded.Length; i++)
            {
                if (encoded[i] >= '0' && encoded[i] <= '9')
                {
                    if (i + 1 >= encoded.Length)
                    {
                        throw new FormatException("После цифры количества в RLE-строке должен идти символ.");
                    }

                    int count = encoded[i] - '0';
                    if (count == 0)
                    {
                        throw new FormatException("Количество повторений в RLE-строке должно быть больше нуля.");
                    }

                    char letter = encoded[++i];
                    sb.Append(letter, count);
                }
                else
                {
                    sb.Append(encoded[i]);
                }
            }

            return sb.ToString();
        }

        public string Encode(string plain)
        {
            if (string.IsNullOrEmpty(plain)) return string.Empty;

            var sb = new StringBuilder();
            for (int i = 0; i < plain.Length; i++)
            {
                char ch = plain[i];
                int count = 1;

                while (i + 1 < plain.Length && plain[i + 1] == ch)
                {
                    count++;
                    i++;
                }

                // Формат RLE использует одну цифру количества (от 1 до 9).
                // Длинные серии разбиваются на несколько допустимых частей.
                while (count > 9)
                {
                    sb.Append('9').Append(ch);
                    count -= 9;
                }

                if (count > 2)
                {
                    sb.Append(count).Append(ch);
                }
                else
                {
                    sb.Append(ch, count);
                }
            }

            return sb.ToString();
        }
    }
}
