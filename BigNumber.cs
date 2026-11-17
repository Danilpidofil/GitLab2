using System;
using System.Text;

namespace GitLab2.Models
{
    public sealed class BigNumber : IComparable<BigNumber>
    {
        private const int Base = 1000;
        private readonly int[] number; // младший блок — индекс 0

        public BigNumber(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                value = "0";

            value = value.Trim();
            // Убираем всё, кроме цифр (например, запятые-разделители)
            var digits = new StringBuilder();
            foreach (var c in value)
                if (char.IsDigit(c)) digits.Append(c);

            if (digits.Length == 0) digits.Append('0');

            // Разбиваем справа налево на блоки по 3 цифры
            int len = digits.Length;
            int blocksCount = (len + Base.ToString().Length - 1) / 3;
            var blocks = new int[blocksCount];

            int pos = len;
            for (int i = 0; i < blocksCount; i++)
            {
                int start = Math.Max(0, pos - 3);
                int blockLen = pos - start;
                blocks[i] = int.Parse(digits.ToString(start, blockLen));
                pos = start;
            }

            number = TrimLeadingZeros(blocks);
        }

        private BigNumber(int[] blocks)
        {
            number = TrimLeadingZeros(blocks);
        }

        // ---------------- Приватные арифметические методы ----------------

        private BigNumber Add(BigNumber other)
        {
            int maxLen = Math.Max(number.Length, other.number.Length);
            var result = new int[maxLen + 1];
            int carry = 0;

            for (int i = 0; i < maxLen; i++)
            {
                int a = i < number.Length ? number[i] : 0;
                int b = i < other.number.Length ? other.number[i] : 0;
                int sum = a + b + carry;
                result[i] = sum % Base;
                carry = sum / Base;
            }
            if (carry > 0) result[maxLen] = carry;

            return new BigNumber(result);
        }

        private BigNumber Subtract(BigNumber other)
        {
            if (this < other) throw new InvalidOperationException("Отрицательный результат не поддерживается");

            var result = new int[number.Length];
            int borrow = 0;

            for (int i = 0; i < number.Length; i++)
            {
                int a = number[i] - borrow;
                int b = i < other.number.Length ? other.number[i] : 0;
                if (a < b)
                {
                    a += Base;
                    borrow = 1;
                }
                else borrow = 0;
                result[i] = a - b;
            }

            return new BigNumber(result);
        }

        private BigNumber Multiply(BigNumber other)
        {
            var result = new int[number.Length + other.number.Length];

            for (int i = 0; i < number.Length; i++)
            {
                int carry = 0;
                for (int j = 0; j < other.number.Length; j++)
                {
                    int cur = result[i + j] + number[i] * other.number[j] + carry;
                    result[i + j] = cur % Base;
                    carry = cur / Base;
                }
                if (carry > 0) result[i + other.number.Length] += carry;
            }

            return new BigNumber(result);
        }

        private BigNumber Divide(int divisor)
        {
            if (divisor <= 0) throw new DivideByZeroException();

            var result = new int[number.Length];
            long remainder = 0;

            for (int i = number.Length - 1; i >= 0; i--)
            {
                long cur = remainder * Base + number[i];
                result[i] = (int)(cur / divisor);
                remainder = cur % divisor;
            }

            return new BigNumber(result);
        }

        // ---------------- Публичные операторы ----------------

        public static BigNumber operator +(BigNumber a, BigNumber b) => a.Add(b);
        public static BigNumber operator -(BigNumber a, BigNumber b) => a.Subtract(b);
        public static BigNumber operator *(BigNumber a, BigNumber b) => a.Multiply(b);
        public static BigNumber operator /(BigNumber a, int d) => a.Divide(d);

        public static BigNumber operator *(BigNumber a, double multiplier)
        {
            // Умножение на дробное: умножаем на 100, потом делим на 100 — сохраняем 2 знака
            var scaled = (int)Math.Round(multiplier * 100);
            return (a * new BigNumber(scaled.ToString())) / 100;
        }

        public static bool operator >(BigNumber a, BigNumber b) => a.CompareTo(b) > 0;
        public static bool operator <(BigNumber a, BigNumber b) => a.CompareTo(b) < 0;
        public static bool operator >=(BigNumber a, BigNumber b) => a.CompareTo(b) >= 0;
        public static bool operator <=(BigNumber a, BigNumber b) => a.CompareTo(b) <= 0;
        public static bool operator ==(BigNumber a, BigNumber b) => a.CompareTo(b) == 0;
        public static bool operator !=(BigNumber a, BigNumber b) => a.CompareTo(b) != 0;

        public int CompareTo(BigNumber other)
        {
            if (other is null) return 1;
            if (number.Length != other.number.Length)
                return number.Length > other.number.Length ? 1 : -1;

            for (int i = number.Length - 1; i >= 0; i--)
            {
                if (number[i] != other.number[i])
                    return number[i] > other.number[i] ? 1 : -1;
            }
            return 0;
        }

        public override bool Equals(object obj) =>
            obj is BigNumber bn && this == bn;

        public override int GetHashCode()
        {
            int hash = 17;
            foreach (var b in number) hash = hash * 31 + b;
            return hash;
        }

        // ---------------- Утилиты ----------------

        private static int[] TrimLeadingZeros(int[] arr)
        {
            int lastNonZero = arr.Length - 1;
            while (lastNonZero > 0 && arr[lastNonZero] == 0) lastNonZero--;
            var trimmed = new int[lastNonZero + 1];
            Array.Copy(arr, trimmed, lastNonZero + 1);
            return trimmed;
        }

        public override string ToString()
        {
            var sb = new StringBuilder();
            for (int i = number.Length - 1; i >= 0; i--)
            {
                if (i == number.Length - 1) sb.Append(number[i]);
                else sb.Append(number[i].ToString("D3"));
            }
            return sb.ToString();
        }
    }
}