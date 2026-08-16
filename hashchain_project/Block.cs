using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hashchain_project
{
    public class Block
    {
        public int BlockNumber { get; set; }
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
        public string TimeStamp { get; set; } = "";
        public string PreviousHash { get; set; } = "";
        public string Hash { get; set; } = "";

        public string returnString()
        {
            return $"Предыдущий хэш: {PreviousHash}\nВремя создания: {TimeStamp}\nТранзакции:\n{GetTransactionsString()}";
        }

        public string GetTransactionsString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (Transaction tx in this.Transactions)
            {
                sb.Append($"Теленок {tx.IdNumber} - {tx.Type} - {tx.TimeStamp}\n");
            }
            return sb.ToString();
        }

    }
}
