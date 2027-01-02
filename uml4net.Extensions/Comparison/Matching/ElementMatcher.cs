// -------------------------------------------------------------------------------------------------
// <copyright file="ElementMatcher.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Extensions.Comparison.Matching
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Logging.Abstractions;

    /// <summary>
    /// The purpose of the <see cref="ElementMatcher"/> is to pair each element of the old model with its counterpart in the
    /// new model, using the <see cref="IMatchingStrategy"/> instances in the order in which they are provided
    /// </summary>
    public class ElementMatcher : IElementMatcher
    {
        /// <summary>
        /// The (injected) <see cref="IMatchingStrategy"/> instances, those whose matches are guesses come last
        /// </summary>
        private readonly List<IMatchingStrategy> matchingStrategies;

        /// <summary>
        /// The (injected) logger
        /// </summary>
        private readonly ILogger<ElementMatcher> logger;

        /// <summary>
        /// Initializes a new instance of the <see cref="ElementMatcher"/> class.
        /// </summary>
        /// <param name="matchingStrategies">
        /// The (injected) <see cref="IMatchingStrategy"/> instances, in the order in which they are tried
        /// </param>
        /// <param name="loggerFactory">
        /// The (injected) <see cref="ILoggerFactory"/> used to set up logging
        /// </param>
        public ElementMatcher(IEnumerable<IMatchingStrategy> matchingStrategies, ILoggerFactory loggerFactory = null)
        {
            if (matchingStrategies == null)
            {
                throw new ArgumentNullException(nameof(matchingStrategies));
            }

            this.matchingStrategies = matchingStrategies.OrderBy(x => x.IsLikely).ToList();
            this.logger = loggerFactory == null ? NullLogger<ElementMatcher>.Instance : loggerFactory.CreateLogger<ElementMatcher>();
        }

        /// <summary>
        /// Matches the elements of two models
        /// </summary>
        /// <param name="oldModel">
        /// The old model
        /// </param>
        /// <param name="newModel">
        /// The new model
        /// </param>
        /// <returns>
        /// The <see cref="IMatchingContext"/> that holds the matches
        /// </returns>
        public IMatchingContext Match(IModelIndex oldModel, IModelIndex newModel)
        {
            var matchingContext = new MatchingContext(oldModel, newModel);

            var index = 0;

            while (index < this.matchingStrategies.Count)
            {
                var strategy = this.matchingStrategies[index];
                var numberOfMatches = matchingContext.Matches.Count;

                strategy.Match(matchingContext);

                this.logger.LogDebug("The {Strategy} strategy matched {Count} elements", strategy.Name, matchingContext.Matches.Count - numberOfMatches);

                // the new matches may allow the earlier, more certain, strategies to match more
                index = index > 0 && matchingContext.Matches.Count > numberOfMatches ? 0 : index + 1;
            }

            return matchingContext;
        }
    }
}
