using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StringManipulation.Tests
{
    //las clases de pueba siempre tienen que ser publicas 
    public class StringOperationsTest
    {
        [Fact]
        public void ConcatenateStrings() {
            //arrange
            var strOperation = new StringOperations();
            //act
            var result = strOperation.ConcatenateStrings("hola", "adios");

            //Assert
            Assert.Equal("hola adios", result);

        }
    }
}
