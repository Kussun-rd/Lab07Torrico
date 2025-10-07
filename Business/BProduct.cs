using Data;
using Entity;
using System;
using System.Collections.Generic;

namespace Business
{
    public class BProduct
    {
        private DProduct data = new DProduct();

        public List<Product> GetAll()
        {
            return data.Read();
        }

        public void Create(Product product)
        {
            data.Create(product);
        }

        public void Update(Product product)
        {
            data.Update(product);
        }

        public void Delete(int productId)
        {
            data.Delete(productId);
        }

        public Product GetById(int productId)
        {
            return data.GetById(productId);
        }
    }
}