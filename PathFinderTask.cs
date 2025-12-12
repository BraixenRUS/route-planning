using System;
using System.Drawing;
using RoutePlanning;

namespace RoutePlanning;

public static class PathFinderTask
{
    public static int[] FindBestCheckpointsOrder(Point[] checkpoints)
    {
        var bestOrder = MakeTrivialPermutation(checkpoints.Length);
        var minLength = double.MaxValue;
        var currentOrder = new int[checkpoints.Length];
        var visited = new bool[checkpoints.Length];
        visited[0] = true;
        (bestOrder, minLength) = FindPath(checkpoints, currentOrder, visited, 1, 0.0, bestOrder, minLength);
        return bestOrder;
    }

    private static int[] MakeTrivialPermutation(int size)
    {
        var order = new int[size];
        for (var i = 0; i < size; i++)
            order[i] = i;
        return order;
    }

    private static (int[] bestOrder, double minLength) FindPath(Point[] checkpoints, int[] currentOrder,
 bool[] visited, int pos, double currentLen, int[] bestOrder, double minLength)
    {
        if (pos == checkpoints.Length)
        {
            if (currentLen < minLength)
            {
                minLength = currentLen;
                var newBestOrder = new int[checkpoints.Length];
                currentOrder.CopyTo(newBestOrder, 0);
                return (newBestOrder, minLength);
            }
            return (bestOrder, minLength);
        }
        for (var i = 0; i < checkpoints.Length; i++)
        {
            if (!visited[i])
            {
                var last = checkpoints[currentOrder[pos - 1]];
                var next = checkpoints[i];
                var dist = last.DistanceTo(next);
                var newLen = currentLen + dist;
                if (newLen >= minLength)
                    continue;
                visited[i] = true;
                currentOrder[pos] = i;
                var result = FindPath(checkpoints, currentOrder, visited, pos + 1, newLen, bestOrder, minLength);
                bestOrder = result.bestOrder;
                minLength = result.minLength;
                visited[i] = false;
            }
        }
        return (bestOrder, minLength);
    }
}