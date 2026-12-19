using BPUA.CodeGeneration.Model;
using BPUA.CodeGeneration.Serialization;

namespace BPUA.CodeGeneration
{
    /// <summary>
    /// Creates the text of a diagram file in one fixed form, so that an imported diagram can be compared with the committed one byte for byte
    /// </summary>
    public static class DiagramFileText
    {
        #region Public Methods
        /// <summary>
        /// Creates the text of a diagram file: indented JSON with CRLF line breaks and a final line break
        /// </summary>
        /// <param name="diagram">Diagram</param>
        /// <returns>File text</returns>
        public static string Create(BpuaDiagram diagram)
        {
            string json = new BpuaDiagramSerializer().ToJsonString(diagram);
            return json.Replace("\r\n", "\n").Replace("\n", "\r\n") + "\r\n";
        }
        #endregion
    }
}
