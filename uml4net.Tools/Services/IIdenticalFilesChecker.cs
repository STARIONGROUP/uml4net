// -------------------------------------------------------------------------------------------------
// <copyright file="IIdenticalFilesChecker.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Tools.Services
{
    using System.Collections.Generic;
    using System.IO;

    /// <summary>
    /// The purpose of the <see cref="IIdenticalFilesChecker"/> is to find out, without reading the models, whether two model
    /// files hold the same model because the files are identical
    /// </summary>
    public interface IIdenticalFilesChecker
    {
        /// <summary>
        /// Queries the SHA-256 hash of two model files when they are identical, and the documents that they refer to are
        /// identical as well
        /// </summary>
        /// <param name="oldModel">
        /// The <see cref="FileInfo"/> of the old model
        /// </param>
        /// <param name="newModel">
        /// The <see cref="FileInfo"/> of the new model
        /// </param>
        /// <param name="pathMap">
        /// a dictionary of key-value pairs used to map PATHMAP references to local xmi files
        /// </param>
        /// <returns>
        /// The hash, or null when the files differ or when it can not be established that the documents they refer to are
        /// identical. The models then have to be read and compared
        /// </returns>
        string QueryHash(FileInfo oldModel, FileInfo newModel, Dictionary<string, string> pathMap);
    }
}
