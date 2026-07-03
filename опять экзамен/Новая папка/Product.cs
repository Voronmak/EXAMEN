using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace опять_экзамен.Новая_папка
{
    class Product
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public decimal Price { get; set; }

        public int Ostatok {  get; set; }

        public string Discribe { get; set; }

        public DateTime DateCreate { get; set; }

        public int CategoryID {  get; set; }
        [ForeignKey(nameof(CategoryID))]
        public Category? Category { get; set; }
    }
}
