using System;
using System.Collections.Generic;
using System.Linq;

namespace Softie.Services
{
    public interface IPressureAnalyticsService
    {
        int[,] FilterSmallClusters(int[,] matrix, int minClusterSize = 10);
        double CalculateContactArea(int[,] matrix, int pressureThreshold = 10);
        bool CheckHighPressureAlert(List<double> peakPressureHistory, double threshold, int consecutiveFrames);
    }

    public class PressureAnalyticsService : IPressureAnalyticsService
    {
        // Requirement 3: Exclude pressure clusters smaller than 10 contiguous pixels
        public int[,] FilterSmallClusters(int[,] matrix, int minClusterSize = 10)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            bool[,] visited = new bool[rows, cols];
            int[,] result = (int[,])matrix.Clone();

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (matrix[r, c] > 0 && !visited[r, c])
                    {
                        var cluster = new List<(int, int)>();
                        GetCluster(matrix, r, c, visited, cluster);

                        if (cluster.Count < minClusterSize)
                        {
                            // Zero out small clusters
                            foreach (var (zr, zc) in cluster)
                            {
                                result[zr, zc] = 0;
                            }
                        }
                    }
                }
            }
            return result;
        }

        private void GetCluster(int[,] matrix, int r, int c, bool[,] visited, List<(int, int)> cluster)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            if (r < 0 || r >= rows || c < 0 || c >= cols || visited[r, c] || matrix[r, c] <= 0)
                return;

            visited[r, c] = true;
            cluster.Add((r, c));

            // Check 4-connectivity
            GetCluster(matrix, r + 1, c, visited, cluster);
            GetCluster(matrix, r - 1, c, visited, cluster);
            GetCluster(matrix, r, c + 1, visited, cluster);
            GetCluster(matrix, r, c - 1, visited, cluster);
        }

        // Requirement 3: Contact Area % of pixels above a configurable lower threshold
        public double CalculateContactArea(int[,] matrix, int pressureThreshold = 10)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int totalPixels = rows * cols;
            int activePixels = 0;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (matrix[r, c] > pressureThreshold)
                    {
                        activePixels++;
                    }
                }
            }

            return (double)activePixels / totalPixels * 100.0;
        }

        // Requirement 3: High Pressure Alert - Trigger when pressure exceeds threshold for N consecutive frames
        public bool CheckHighPressureAlert(List<double> peakPressureHistory, double threshold, int consecutiveFrames)
        {
            if (peakPressureHistory.Count < consecutiveFrames) return false;

            // Check the last N frames
            for (int i = 0; i < consecutiveFrames; i++)
            {
                int index = peakPressureHistory.Count - 1 - i;
                if (peakPressureHistory[index] < threshold)
                {
                    return false;
                }
            }
            return true;
        }
    }
}