using System;
using System.Collections.Generic;
using System.Text;

namespace AndersDanielSantos_20241930055_ShikimoriApp
{
    using Newtonsoft.Json;

    public class Anime
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("score")]
        public string Score { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("episodes")]
        public int Episodes { get; set; }
    }
}