using System;
using System.Collections.Generic;

namespace CSharp.Activity.Collections
{
    public class CustomerInfoCollection
    {
        private readonly List<CustomerInfo> customers;

        public CustomerInfoCollection()
        {
            customers = new List<CustomerInfo>();
        }

        public int Add(CustomerInfo customerInfo)
        {
            if (customerInfo == null)
            {
                throw new ArgumentNullException(nameof(customerInfo));
            }

            if (customers.Contains(customerInfo))
            {
                return -1;
            }

            customers.Add(customerInfo);

            return customers.Count - 1;
        }

        public void Insert(int index, CustomerInfo customerInfo)
        {
            if (customerInfo == null)
            {
                throw new ArgumentNullException(nameof(customerInfo));
            }

            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            if (customers.Contains(customerInfo))
            {
                return;
            }

            if (index > customers.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            customers.Insert(index, customerInfo);
        }

        public void Remove(CustomerInfo customerInfo)
        {
            if (customerInfo == null)
            {
                throw new ArgumentNullException(nameof(customerInfo));
            }

            customers.Remove(customerInfo);
        }

        public bool Contains(CustomerInfo customerInfo)
        {
            if (customerInfo == null)
            {
                throw new ArgumentNullException(nameof(customerInfo));
            }

            return customers.Contains(customerInfo);
        }

        public int IndexOf(CustomerInfo customerInfo)
        {
            if (customerInfo == null)
            {
                throw new ArgumentNullException(nameof(customerInfo));
            }

            return customers.IndexOf(customerInfo);
        }

        public CustomerInfo this[int index]
        {
            get
            {
                if (index < 0 || index >= customers.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }

                return customers[index];
            }
            set
            {
                if (index < 0 || index >= customers.Count)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }

                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value));
                }

                if (customers.Contains(value) && !ReferenceEquals(customers[index], value))
                {
                    return;
                }

                customers[index] = value;
            }
        }

        public int Count
        {
            get
            {
                return customers.Count;
            }
        }
    }
}