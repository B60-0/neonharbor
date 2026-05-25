using System;
using NeonHarbor.Core.Contracts;

namespace NeonHarbor.Gameplay.Routing
{
    public enum RouteEndpointKind
    {
        Container,
        StationInput,
        StationOutput,
        LoadingBay
    }

    public readonly record struct RouteEndpoint
    {
        public RouteEndpoint(string endpointId, string propertyId, RouteEndpointKind kind)
        {
            EndpointId = new StableId(endpointId).Value;
            PropertyId = new StableId(propertyId).Value;
            Kind = kind;
        }

        public string EndpointId { get; }
        public string PropertyId { get; }
        public RouteEndpointKind Kind { get; }
    }

    public sealed class EmployeeRoute
    {
        public EmployeeRoute(
            string routeId,
            string propertyId,
            RouteEndpoint source,
            RouteEndpoint destination,
            int priority,
            string itemId,
            int maxQuantity = 1)
        {
            if (priority < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(priority), "Route priority must be zero or greater.");
            }

            if (maxQuantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxQuantity), "Route quantity must be positive.");
            }

            RouteId = new StableId(routeId).Value;
            PropertyId = new StableId(propertyId).Value;
            Source = source;
            Destination = destination;
            Priority = priority;
            ItemId = new StableId(itemId).Value;
            MaxQuantity = maxQuantity;

            if (source.PropertyId != PropertyId || destination.PropertyId != PropertyId)
            {
                throw new ArgumentException("Route endpoints must belong to the route property.");
            }
        }

        public string RouteId { get; }
        public string PropertyId { get; }
        public RouteEndpoint Source { get; }
        public RouteEndpoint Destination { get; }
        public int Priority { get; }
        public string ItemId { get; }
        public int MaxQuantity { get; }
    }
}
