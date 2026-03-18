using Notification.Application.DTOs.Requests;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notification.Application.Commands
{
    public class CreateNotificationCommands
    {
        public class CreateNotificationCommand
        {
            public CreateNotificationRequest Request { get; set; }
            //Trong hệ thống lớn, command thường đi kèm MediatR pipeline.
        }
    }
}