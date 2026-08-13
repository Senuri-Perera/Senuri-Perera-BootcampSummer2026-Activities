using CSharp.Activity.Datastore;
using System;

namespace CSharp.Activity.Datastore
{
    public class ArrayStore<T> : AbstractArrayStore<T>
    {
        /// <summary>
        /// Default constructor.
        /// Calls the base constructor.
        /// </summary>
        public ArrayStore()
            : base()
        {
        }

        /// <summary>
        /// Constructor to initialize the data structure to the specified size.
        /// </summary>
        /// <param name="size">The maximum length of the array.</param>
        public ArrayStore(int size)
            : base(size)
        {
        }

        /// <summary>
        /// Adds an object to the end of the array.
        /// </summary>
        public override int Add(T argToAdd)
        {
            // Null values are not allowed for reference types
            if (!typeof(T).IsValueType && argToAdd == null)
            {
                throw new ArgumentNullException(
                    "argToAdd",
                    "Input value cannot be null"
                );
            }

            // Cannot add if the array is full
            if (IsFull())
            {
                return NOT_IN_STRUCTURE;
            }

            // Add at the end
            this[Count] = argToAdd;

            // Increase number of stored objects
            Count++;

            // Return index where object was added
            return Count - 1;
        }

        /// <summary>
        /// Removes an object from the specified index.
        /// </summary>
        public override void RemoveAt(int removeObjectIndex)
        {
            // Cannot remove from an empty array
            if (Count == 0)
            {
                throw new InvalidOperationException(
                    "Cannot remove an object from an empty array."
                );
            }

            // Validate index
            if (removeObjectIndex < 0 || removeObjectIndex >= Count)
            {
                throw new ArgumentOutOfRangeException(
                    "removeObjectIndex",
                    "Index is outside the array."
                );
            }

            // Shift all elements after the removed item one position left
            for (int i = removeObjectIndex; i < Count - 1; i++)
            {
                this[i] = this[i + 1];
            }

            // Clear the last occupied position
            this[Count - 1] = default(T);

            // Decrease count
            Count--;
        }

        /// <summary>
        /// Removes the specified object from the array.
        /// </summary>
        public override void Remove(T argToRemove)
        {
            // Null values are not allowed for reference types
            if (!typeof(T).IsValueType && argToRemove == null)
            {
                throw new ArgumentNullException(
                    "argToRemove",
                    "Input value cannot be null"
                );
            }

            // Find the object
            int index = IndexOf(argToRemove);

            // Object was not found
            if (index == NOT_IN_STRUCTURE)
            {
                throw new InvalidOperationException(
                    "Object was not found in the array."
                );
            }

            // Remove it using its index
            RemoveAt(index);
        }

        /// <summary>
        /// Inserts an object at the specified index.
        /// </summary>
        public override int Insert(T argToInsert, int indexToInsert)
        {
            // Null values are not allowed for reference types
            if (!typeof(T).IsValueType && argToInsert == null)
            {
                throw new ArgumentNullException(
                    "argToInsert",
                    "Input value cannot be null"
                );
            }

            // Cannot insert if array is full
            if (IsFull())
            {
                return NOT_IN_STRUCTURE;
            }

            // Valid insertion positions are 0 through Count
            if (indexToInsert < 0 || indexToInsert > Count)
            {
                throw new ArgumentOutOfRangeException(
                    "indexToInsert",
                    "Index is outside the array."
                );
            }

            // Shift existing elements one position to the right
            for (int i = Count; i > indexToInsert; i--)
            {
                this[i] = this[i - 1];
            }

            // Put new object in requested position
            this[indexToInsert] = argToInsert;

            // Increase count
            Count++;

            // Return inserted object's index
            return indexToInsert;
        }
    }
}