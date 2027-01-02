// -------------------------------------------------------------------------------------------------
// <copyright file="IModelLoader.cs" company="Starion Group S.A.">
//
//   SPDX-FileCopyrightText: 2019-2026 Starion Group S.A.
//   SPDX-License-Identifier: Apache-2.0
//
// </copyright>
// ------------------------------------------------------------------------------------------------

namespace uml4net.Reporting.Loaders
{
    using System.Collections.Generic;
    using System.IO;

    using uml4net.xmi.Readers;

    /// <summary>
    /// The purpose of the <see cref="IModelLoader"/> is to read the UML model of which a report is generated
    /// </summary>
    public interface IModelLoader
    {
        /// <summary>
        /// Loads a UML model
        /// </summary>
        /// <param name="modelPath">
        /// the path to the Uml model that is to be loaded
        /// </param>
        /// <param name="rootDirectory">
        /// The base directory path used as the local root for resolving referenced XMI files.
        /// </param>
        /// <param name="useStrictReading">
        /// A value indicating whether to use strict reading. When Strict Reading is set to true the
        /// reader will throw an exception if it encounters an unknown element or attribute.
        /// Otherwise, it will ignore the unknown element or attribute and log a warning.
        /// </param>
        /// <param name="pathMap">
        /// a dictionary of key-value pairs used to map PATHMAP references to local xmi files
        /// </param>
        /// <returns>
        /// the <see cref="XmiReaderResult"/>
        /// </returns>
        XmiReaderResult Load(FileInfo modelPath, DirectoryInfo rootDirectory, bool useStrictReading, Dictionary<string, string> pathMap);
    }
}
