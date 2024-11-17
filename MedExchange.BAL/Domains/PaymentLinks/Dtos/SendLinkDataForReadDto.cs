using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedExchange.BAL.Domains.PaymentLinks.Dtos
{
    public record SendLinkDataForReadDto
    {
        public Guid Id { get; set; } 
        public string PaymentLink {  get; set; }
    }
}
