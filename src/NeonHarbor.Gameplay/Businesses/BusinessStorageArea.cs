using System;

namespace NeonHarbor.Gameplay.Businesses
{
    public sealed class BusinessStorageArea
    {
        public BusinessStorageArea(string businessId, string containerId, int buildableSize, int employeeCapacity)
        {
            if (string.IsNullOrWhiteSpace(businessId))
            {
                throw new ArgumentException("Business ID is required.", "businessId");
            }

            if (string.IsNullOrWhiteSpace(containerId))
            {
                throw new ArgumentException("Container ID is required.", "containerId");
            }

            if (buildableSize < 0)
            {
                throw new ArgumentOutOfRangeException("buildableSize", "Buildable size must not be negative.");
            }

            if (employeeCapacity < 0)
            {
                throw new ArgumentOutOfRangeException("employeeCapacity", "Employee capacity must not be negative.");
            }

            BusinessId = businessId;
            ContainerId = containerId;
            BuildableSize = buildableSize;
            EmployeeCapacity = employeeCapacity;
        }

        public string BusinessId { get; private set; }

        public string ContainerId { get; private set; }

        public int BuildableSize { get; private set; }

        public int EmployeeCapacity { get; private set; }

        public bool SupportsEmployees
        {
            get { return EmployeeCapacity > 0; }
        }
    }
}
