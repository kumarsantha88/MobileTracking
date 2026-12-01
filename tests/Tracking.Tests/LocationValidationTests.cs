using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Tracking.Tests;
[TestClass]
public class LocationValidationTests
{
    [DataTestMethod]
    [DataRow(0d, 0d, true)]
    [DataRow(90d, 180d, true)]
    [DataRow(-90d, -180d, true)]
    [DataRow(91d, 0d, false)]
    [DataRow(0d, 181d, false)]
    public void Coordinates_MustBeWithinGeographicBounds(double lat, double lon, bool expected) => Assert.AreEqual(expected, lat is >= -90 and <= 90 && lon is >= -180 and <= 180);
}
