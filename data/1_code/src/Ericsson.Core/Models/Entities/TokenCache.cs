using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ericsson.Core.Models.Entities
{
    [Table(nameof(TokenCache), Schema = Schemas.Eri)]
    public class TokenCache
    {
        [StringLength(449)]
        public string Id { get; set; }

        [Required]
        public byte[] Value { get; set; }

        public DateTimeOffset ExpiresAtTime { get; set; }

        public long? SlidingExpirationInSeconds { get; set; }

        public DateTimeOffset? AbsoluteExpiration { get; set; }
    }
}
