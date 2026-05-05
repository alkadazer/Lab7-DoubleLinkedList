using System;
using System.Collections;
using System.Collections.Generic;

namespace OP7;

public class DoubleLinkedList : IEnumerable<long>
{
    private Node? head;
    private Node? tail;
    private int count;

    private class Node
    {
        public long Data { get; set; }

        public Node? Next { get; set; }

        public Node? Previous { get; set; }

        public Node(long data)
        {
            this.Data = data;
        }
    }

    public DoubleLinkedList()
    {
        this.count = 0;
    }

    public int Count => this.count;

    public void Add(long data)
    {
        Node newNode = new Node(data);

        if (this.head is null)
        {
            this.head = newNode;
            this.tail = newNode;
        }
        else
        {
            this.tail!.Next = newNode;
            newNode.Previous = this.tail;
            this.tail = newNode;
        }

        this.count++;
    }

    public long this[int index]
    {
        get
        {
            return this.GetNodeAt(index).Data;
        }
    }

    public void RemoveAt(int index)
    {
        this.RemoveNode(this.GetNodeAt(index));
    }

    public int GetFirstMultipleOf(long divisor)
    {
        if (divisor == 0) throw new ArgumentException("Дільник не може бути 0", nameof(divisor));

        int index = 0;
        Node? currentNode = this.head;

        while (currentNode is not null)
        {
            if (currentNode.Data % divisor == 0 && currentNode.Data != 0)
            {
                return index;
            }

            currentNode = currentNode.Next!;
            index++;
        }

        return -1;
    }

    public long GetSumOfEvenPos()
    {
        long sum = 0;
        Node? currentNode = this.head;
        int position = 1;

        while (currentNode is not null)
        {
            if (position % 2 == 0)
            {
                sum += currentNode.Data;
            }

            position++;
            currentNode = currentNode.Next;
        }

        return sum;
    }

    public DoubleLinkedList GetElementsGreaterThan(long value)
    {
        DoubleLinkedList resultList = new DoubleLinkedList();
        Node? currentNode = this.head;

        while (currentNode is not null)
        {
            if (currentNode.Data > value)
            {
                resultList.Add(currentNode.Data);
            }

            currentNode = currentNode.Next;
        }

        return resultList;
    }

    public void RemoveBiggerThanAvg()
    {
        if (count == 0) return;

        long sum = 0;
        Node? currentNode = this.head;

        while (currentNode is not null)
        {
            sum += currentNode.Data;

            currentNode = currentNode.Next;
        }

        double avg = (double)sum / this.count;
        currentNode = this.head;

        while (currentNode is not null)
        {
            Node temp = currentNode;
            currentNode = currentNode.Next;

            if (temp.Data > avg)
            {
                this.RemoveNode(temp);
            }
        }
    }

    public IEnumerator<long> GetEnumerator()
    {
        Node? currentNode = this.head;

        while (currentNode is not null)
        {
            yield return currentNode.Data;
            currentNode = currentNode.Next;
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return this.GetEnumerator();
    }

    private Node GetNodeAt(int index)
    {
        if (index < 0 || index >= this.count)
        {
            throw new IndexOutOfRangeException("Індекс поза межами списку.");
        }

        Node currentNode = this.head!;

        for (int i = 0; i < index; i++)
        {
            currentNode = currentNode.Next!;
        }

        return currentNode;
    }

    private void RemoveNode(Node node)
    {
        if (node.Previous is not null)
        {
            node.Previous.Next = node.Next;
        }
        else
        {
            this.head = node.Next;
        }

        if (node.Next is not null)
        {
            node.Next.Previous = node.Previous;
        }
        else
        {
            this.tail = node.Previous;
        }

        this.count--;
    }
}
