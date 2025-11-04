/* Assignment 11.2.1.cs
You are given an array prices where prices[i] is the price of a given stock on the ith day.
You want to maximize your profit by choosing a single day to buy one stock and choosing a different day in the future to sell that stock.
Return the maximum profit you can achieve from this transaction. If you cannot achieve any profit, return 0.

Example 1:
Input: prices = [7,1,5,3,6,4]
Output: 5
Explanation: Buy on day 2 (price = 1) and sell on day 5 (price = 6), profit = 6-1 = 5.
Note that buying on day 2 and selling on day 1 is not allowed because you must buy before you sell.

Example 2:
Input: prices = [7,6,4,3,1]
Output: 0
Explanation: In this case, no transactions are done and the max profit = 0.
*/
namespace Assignment_11._2._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] prices1 = { 7, 1, 5, 3, 6, 4 };
            int[] prices2 = { 7, 6, 4, 3, 1 };

            MaxProfit(prices1);
            MaxProfit(prices2);
        }

        static int MaxProfit(int[] prices)
        {
            int minPrice = int.MaxValue;
            int maxProfit = 0;
            int buyIndex = 0;
            int sellIndex = 0;
            int currentBuyIndex = 0;

            // Iterate through the prices array
            for (int i = 0; i < prices.Length; i++)
            {
                if (prices[i] < minPrice)
                {
                    minPrice = prices[i]; // Update minimum price
                    currentBuyIndex = i; // Track the index of minimum price
                }
                // Check if selling at current price yields a higher profit than the current maximum profit
                else if (prices[i] - minPrice > maxProfit)
                {
                    maxProfit = prices[i] - minPrice; // Update maximum profit
                    buyIndex = currentBuyIndex; // Set buy index
                    sellIndex = i; // Set sell index
                }
            }
            
            // Print results
            string arrayStr = "[" + string.Join(", ", prices) + "]";
            if (maxProfit > 0)
            {
                Console.WriteLine($"Max Profit for {arrayStr} by buying at index {buyIndex} (price: {prices[buyIndex]}) and selling at index {sellIndex} (price: {prices[sellIndex]}) for a profit of {maxProfit}");
            }
            else
            {
                Console.WriteLine($"Max Profit for {arrayStr}: No profit possible, return {maxProfit}");
            }

            return maxProfit;
        }
    }
}