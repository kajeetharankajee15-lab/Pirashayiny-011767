using System;
using System.Collections.Generic;


namespace bank_application
{
    public class Transaction
    {
        public DateTime Date{get; set;}
        public string Type{get; set;}
        public decimal Amount {get; set;}
        public decimal BalanceAfter{get; set;}
        
    }
}
