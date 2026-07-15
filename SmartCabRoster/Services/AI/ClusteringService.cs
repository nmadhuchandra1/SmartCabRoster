using SmartCabRoster.Models;

namespace SmartCabRoster.Services.AI;

public interface IClusteringService
{
    Task<List<EmployeeCluster>> ClusterEmployeesByLocationAsync(List<Booking> bookings, int numberOfClusters);
    double CalculateDistance(double lat1, double lon1, double lat2, double lon2);
    Task<List<Booking>> OptimizePickupOrderAsync(List<Booking> bookings, double officeLat, double officeLon);
}

public class ClusteringService : IClusteringService
{
    private readonly Random _random = new();

    public async Task<List<EmployeeCluster>> ClusterEmployeesByLocationAsync(List<Booking> bookings, int numberOfClusters)
    {
        await Task.CompletedTask; // For async signature

        if (bookings.Count == 0)
            return new List<EmployeeCluster>();

        if (numberOfClusters <= 0)
            numberOfClusters = 1;

        // Handle case where we have more clusters than bookings
        if (numberOfClusters > bookings.Count)
            numberOfClusters = bookings.Count;

        // Initialize clusters with random centroids
        var clusters = InitializeClusters(bookings, numberOfClusters);

        // K-means iteration
        bool changed = true;
        int maxIterations = 100;
        int iteration = 0;

        while (changed && iteration < maxIterations)
        {
            changed = false;
            iteration++;

            // Assign bookings to nearest cluster
            foreach (var booking in bookings)
            {
                var nearestCluster = FindNearestCluster(booking, clusters);
                if (!nearestCluster.Bookings.Contains(booking))
                {
                    // Remove from old cluster
                    foreach (var cluster in clusters)
                    {
                        if (cluster.Bookings.Contains(booking))
                        {
                            cluster.Bookings.Remove(booking);
                            break;
                        }
                    }

                    // Add to new cluster
                    nearestCluster.Bookings.Add(booking);
                    changed = true;
                }
            }

            // Recalculate centroids
            foreach (var cluster in clusters)
            {
                if (cluster.Bookings.Count > 0)
                {
                    cluster.CentroidLatitude = cluster.Bookings.Average(b => b.PickupLatitude);
                    cluster.CentroidLongitude = cluster.Bookings.Average(b => b.PickupLongitude);
                }
            }
        }

        // Remove empty clusters and renumber
        var finalClusters = clusters.Where(c => c.Bookings.Count > 0).ToList();
        for (int i = 0; i < finalClusters.Count; i++)
        {
            finalClusters[i].ClusterId = i + 1;
        }

        return finalClusters;
    }

    private List<EmployeeCluster> InitializeClusters(List<Booking> bookings, int numberOfClusters)
    {
        var clusters = new List<EmployeeCluster>();
        var selectedIndices = new HashSet<int>();

        // Select random bookings as initial centroids
        for (int i = 0; i < numberOfClusters; i++)
        {
            int index;
            do
            {
                index = _random.Next(bookings.Count);
            } while (selectedIndices.Contains(index));

            selectedIndices.Add(index);

            clusters.Add(new EmployeeCluster
            {
                ClusterId = i + 1,
                CentroidLatitude = bookings[index].PickupLatitude,
                CentroidLongitude = bookings[index].PickupLongitude,
                Bookings = new List<Booking>()
            });
        }

        return clusters;
    }

    private EmployeeCluster FindNearestCluster(Booking booking, List<EmployeeCluster> clusters)
    {
        EmployeeCluster? nearest = null;
        double minDistance = double.MaxValue;

        foreach (var cluster in clusters)
        {
            var distance = CalculateDistance(
                booking.PickupLatitude,
                booking.PickupLongitude,
                cluster.CentroidLatitude,
                cluster.CentroidLongitude
            );

            if (distance < minDistance)
            {
                minDistance = distance;
                nearest = cluster;
            }
        }

        return nearest!;
    }

    public double CalculateDistance(double lat1, double lon1, double lat2, double lon2)
    {
        // Haversine formula
        const double R = 6371; // Earth's radius in kilometers

        var dLat = DegreesToRadians(lat2 - lat1);
        var dLon = DegreesToRadians(lon2 - lon1);

        var a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
                Math.Sin(dLon / 2) * Math.Sin(dLon / 2);

        var c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        var distance = R * c;

        return distance;
    }

    private double DegreesToRadians(double degrees)
    {
        return degrees * Math.PI / 180.0;
    }

    public async Task<List<Booking>> OptimizePickupOrderAsync(List<Booking> bookings, double officeLat, double officeLon)
    {
        await Task.CompletedTask; // For async signature

        if (bookings.Count <= 1)
            return bookings;

        // Nearest Neighbor algorithm (greedy approach to TSP)
        var ordered = new List<Booking>();
        var remaining = new List<Booking>(bookings);

        double currentLat = officeLat;
        double currentLon = officeLon;

        while (remaining.Count > 0)
        {
            Booking? nearest = null;
            double minDistance = double.MaxValue;

            foreach (var booking in remaining)
            {
                var distance = CalculateDistance(currentLat, currentLon, booking.PickupLatitude, booking.PickupLongitude);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = booking;
                }
            }

            if (nearest != null)
            {
                ordered.Add(nearest);
                remaining.Remove(nearest);
                currentLat = nearest.PickupLatitude;
                currentLon = nearest.PickupLongitude;
            }
        }

        return ordered;
    }
}
