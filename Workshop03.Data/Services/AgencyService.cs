namespace Workshop03.Data.Services
{
    /// <summary>
    /// Service class for managing travel agency operations including CRUD operations, relationships, and validation.
    /// </summary>
    public class AgencyService : IAgencyService
    {

        #region CRUD Methods

        /// <summary>
        /// Retrieves all agencies from the database.
        /// </summary>
        /// <returns>A collection of all agencies.</returns>
        public Task<IEnumerable<AgencyDTO>> GetAllAgencies()
        {
            using var context = new TravelExpertsContext();

            var agency = context.Agencies
                .AsNoTracking()
                .Select(a => new AgencyDTO
            {
                AgencyId = a.AgencyId,
                AgncyAddress = a.AgncyAddress,
                AgncyCity = a.AgncyCity,
                AgncyProv = a.AgncyProv,
                AgncyPostal = a.AgncyPostal,
                AgncyCountry = a.AgncyCountry,
                AgncyPhone = a.AgncyPhone,
                AgncyFax = a.AgncyFax
            }).ToList();

            return Task.FromResult<IEnumerable<AgencyDTO>>(agency);
        }

        /// <summary>
        /// Creates a new agency in the database.
        /// </summary>
        /// <param name="agencyDTO">The agency data transfer object containing the agency information.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the created agency DTO.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <paramref name="agencyDTO"/> is null.</exception>
        public Task<AgencyDTO> CreateAgency(AgencyDTO agencyDTO)
        {
            using var context = new TravelExpertsContext();

            if (context.Agencies.Any(a => a.AgncyAddress == agencyDTO.AgncyAddress))
            {
                throw new InvalidOperationException("An agency with the same address, city, and province already exists.");
            }

            if (agencyDTO != null)
            {
                var agency = new Agency
                {
                    AgencyId = agencyDTO.AgencyId,
                    AgncyAddress = agencyDTO.AgncyAddress,
                    AgncyCity = agencyDTO.AgncyCity,
                    AgncyProv = agencyDTO.AgncyProv,
                    AgncyPostal = agencyDTO.AgncyPostal,
                    AgncyCountry = agencyDTO.AgncyCountry,
                    AgncyPhone = agencyDTO.AgncyPhone,
                    AgncyFax = agencyDTO.AgncyFax
                } ?? throw new ArgumentNullException(nameof(agencyDTO), "Agency data cannot be null.");

                context.Agencies.Add(agency);
                context.SaveChanges();

                return Task.FromResult(agencyDTO);
            }

            throw new ArgumentNullException(nameof(agencyDTO));
        }

        /// <summary>
        /// Retrieves a specific agency by its ID.
        /// </summary>
        /// <param name="agencyId">The unique identifier of the agency.</param>
        /// <returns>The agency if found.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the agency is not found.</exception>
        public Task<AgencyDTO> GetAgencyById(int agencyId)
        {
            using var context = new TravelExpertsContext();

            var agency = context.Agencies
                .Where(a => a.AgencyId == agencyId)
                .Select(a => new AgencyDTO
                {
                    AgencyId = a.AgencyId,
                    AgncyAddress = a.AgncyAddress,
                    AgncyCity = a.AgncyCity,
                    AgncyProv = a.AgncyProv,
                    AgncyPostal = a.AgncyPostal,
                    AgncyCountry = a.AgncyCountry,
                    AgncyPhone = a.AgncyPhone,
                    AgncyFax = a.AgncyFax
                })
                .FirstOrDefault() ?? throw new InvalidOperationException($"Agency with ID {agencyId} not found.");
            return Task.FromResult(agency);
        }

        /// <summary>
        /// Updates an existing agency with new information.
        /// </summary>
        /// <param name="agencyDTO">The agency data transfer object containing the updated information.</param>
        /// <param name="agencyId">The unique identifier of the agency to update.</param>
        /// <returns>The updated agency.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the agency is not found.</exception>
        /// <remarks>
        /// Only non-null properties in the agencyDTO parameter will be updated. Existing values are preserved for null properties.
        /// </remarks>
        public Task<AgencyDTO> UpdateAgency(AgencyDTO agencyDTO, int agencyId)
        {
            using var context = new TravelExpertsContext();

            if (context.Agencies.Any(a => a.AgncyAddress == agencyDTO.AgncyAddress &&
                                         a.AgencyId != agencyId))
            {
                throw new InvalidOperationException("An agency with the same address, city, and province already exists.");
            }

            var existingAgency = context.Agencies.Find(agencyId) ?? throw new InvalidOperationException($"Agency with ID {agencyId} not found.");

            existingAgency.AgncyAddress = agencyDTO.AgncyAddress ?? existingAgency.AgncyAddress;
            existingAgency.AgncyCity = agencyDTO.AgncyCity ?? existingAgency.AgncyCity;
            existingAgency.AgncyProv = agencyDTO.AgncyProv ?? existingAgency.AgncyProv;
            existingAgency.AgncyPostal = agencyDTO.AgncyPostal ?? existingAgency.AgncyPostal;
            existingAgency.AgncyCountry = agencyDTO.AgncyCountry ?? existingAgency.AgncyCountry;
            existingAgency.AgncyPhone = agencyDTO.AgncyPhone ?? existingAgency.AgncyPhone;
            existingAgency.AgncyFax = agencyDTO.AgncyFax ?? existingAgency.AgncyFax;

            context.SaveChanges();
            return Task.FromResult(agencyDTO);
        }


        /// <summary>
        /// Deletes an agency from the database by its ID.
        /// </summary>
        /// <param name="agencyId">The unique identifier of the agency to delete.</param>
        /// <returns>True if the agency was successfully deleted.</returns>
        /// <exception cref="InvalidOperationException">Thrown when the agency is not found.</exception>
        public Task<bool> DeleteAgency(int agencyId)
        {
            using var context = new TravelExpertsContext();
            var existingAgency = context.Agencies.Find(agencyId) ?? throw new InvalidOperationException($"Agency with ID {agencyId} not found.");
            context.Agencies.Remove(existingAgency);

            context.SaveChanges();

            return Task.FromResult(true);
        }
        #endregion

        #region Relationship Methods

        /// <summary>
        /// Retrieves all agents associated with a specific agency.
        /// </summary>
        /// <param name="agencyId">The unique identifier of the agency.</param>
        /// <returns>A collection of agents belonging to the specified agency.</returns>
        public Task<IEnumerable<AgentDTO>> GetAgentsByAgencyId(int agencyId)
        {
            using var context = new TravelExpertsContext();

            var agents = context.Agents
                .Where(a => a.AgencyId == agencyId)
                .Select(a => new AgentDTO
                {
                    AgentId = a.AgentId,
                    AgtFirstName = a.AgtFirstName,
                    AgtLastName = a.AgtLastName,
                    AgtBusPhone = a.AgtBusPhone,
                    AgtEmail = a.AgtEmail,
                    AgtPosition = a.AgtPosition
                }).ToList();

            return Task.FromResult<IEnumerable<AgentDTO>>(agents);

        }

        /// <summary>
        /// Gets the count of agents associated with a specific agency.
        /// </summary>
        /// <param name="agencyId">The unique identifier of the agency.</param>
        /// <returns>The number of agents belonging to the agency.</returns>
        public Task<int> GetAgentCountByAgency(int agencyId)
        {
            using var context = new TravelExpertsContext();
            var count = context.Agents.Count(a => a.AgencyId == agencyId);

            return Task.FromResult(count);
        }
        #endregion

        public Task<int> GetCount()
        {
            using var context = new TravelExpertsContext();

            var count = context.Agencies.Count();

            return Task.FromResult(count);
        }


        #region Validation

        /// <summary>
        /// Checks if an agency exists in the database.
        /// </summary>
        /// <param name="agencyId">The unique identifier of the agency to verify.</param>
        /// <returns>True if the agency exists; otherwise, false.</returns>
        public Task<bool> AgencyExists(int agencyId)
        {
            using var context = new TravelExpertsContext();

            var exists = context.Agencies.Any(a => a.AgencyId == agencyId);

            return Task.FromResult(exists);
        }

        /// <summary>
        /// Determines if an agency has any agents associated with it.
        /// </summary>
        /// <param name="agencyId">The unique identifier of the agency to check.</param>
        /// <returns>True if the agency has one or more agents; otherwise, false.</returns>
        /// <remarks>
        /// This method should be called before deleting an agency to ensure referential integrity.
        /// </remarks>
        public Task<bool> HasActiveAgents(int agencyId)
        {
            using var context = new TravelExpertsContext();
            var hasAgents = context.Agents.Any(a => a.AgencyId == agencyId);

            return Task.FromResult(hasAgents);
        }

        #endregion
    }
}
