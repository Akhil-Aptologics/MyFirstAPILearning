namespace MyFirstAPILearning.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }  
        public int Stock { get; set; }
    }
}
//Every product has an Id (number). People can read it (get) and change it (set).