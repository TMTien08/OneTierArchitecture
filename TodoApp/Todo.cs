using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoApp
{
    public class Todo
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public bool IsSuccess { get; set; }
        public override string ToString()
        {
            return $"[{(IsSuccess ? "x" : " ")}] {Id} ({Title})";
        }

    }
}
