using UnityEngine;
using System.Collections.Generic;

public class CustomerManager : MonoBehaviour, ICustomerProvider
{
    [SerializeField]
    private List<CustomerData> customerDatabase = new();
    private readonly List<CustomerData> queue = new();
    private CustomerData lastCustomer;

    public CustomerData GetNextCustomer()
    {
        if (queue.Count == 0)
        {
            foreach (CustomerData customer in customerDatabase)
                if (customer != null && customer.preferredRecipe != null && !queue.Contains(customer))
                    queue.Add(customer);
        }
        if (queue.Count == 0) return null;

        int index = Random.Range(0, queue.Count);
        if (queue.Count > 1 && queue[index] == lastCustomer)
            index = (index + Random.Range(1, queue.Count)) % queue.Count;

        lastCustomer = queue[index];
        queue.RemoveAt(index);
        return lastCustomer;
    }

    public CustomerData GetRandomCustomer()
    {
        if (customerDatabase.Count == 0)
            return null;

        int index = Random.Range(0, customerDatabase.Count);

        return customerDatabase[index];
    }
}