using System;
using System.Collections.Generic;
using System.Text;

namespace lab_10.BD
{
    internal class Orders
    {
        int Id { get; set; }
        float Number { get; set; }
        DateTime OrderDate { get; set; }
        DateTime DeliveryDate { get; set; }
        int PickupPointId { get; set; }
        int UserId { get; set; }
        float Code { get; set; }
        int StatusId { get; set; }
    }
}
