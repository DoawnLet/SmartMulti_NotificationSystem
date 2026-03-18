using System;
using System.Collections.Generic;
using System.Text;

namespace Notification.Application.Queries
{
    public class GetUserNotificationQuery
    {
        public class GetUserNotificationsQuery
        {
            public Guid UserId { get; set; }
        }
    }
}