using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BankApplication.Entity.Dto
{
    public abstract class Result
    {
        public List<Errors> Errors { get; set; } = new List<Errors>();
        public bool IsError => Errors != null && Errors.Any();
    }

    public class Result<T>
    {
        public T Response { get; set; }
        public List<Errors> Errors { get; set; } = new List<Errors>();
    }
}
