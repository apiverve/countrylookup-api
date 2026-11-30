using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.CountryLookup
{
    /// <summary>
    /// Query options for the Country Lookup API
    /// </summary>
    public class CountryLookupQueryOptions
    {
        /// <summary>
        /// The country name or ISO code to look up (e.g., USA). Native names (Deutschland, España), dotted codes (U.S., U.K.) and England, Scotland, Wales or Northern Ireland are accepted
        /// </summary>
        [JsonProperty("country")]
        public string Country { get; set; }

        /// <summary>
        /// Specify if you would like to return all major cities of the country found
        /// </summary>
        [JsonProperty("majorcities")]
        public bool? Majorcities { get; set; }

        /// <summary>
        /// Set to true to add demonyms, land area in square kilometers, and UN membership to each country
        /// </summary>
        [JsonProperty("details")]
        public bool? Details { get; set; }
    }
}
