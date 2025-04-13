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
        [Fact]
        public void IsPalindrome_True() //se agrega _true porque es el escenario que estamos probando
        {
            //arrange
            var strOperation = new StringOperations();

            //act
            var result = strOperation.IsPalindrome("anitalavalatina");
            var result2 = strOperation.IsPalindrome("reconocer");

            //assert
            //como el metodo regresa un bool utilizamos TRUE
            Assert.True(result,"aqui le puedes agregar un mensaje");
            Assert.True(result2);

        }
        [Fact]
        public void IsPalindrome_False() //se agrega _false porque es el escenario que estamos probando
        {
            //arrange
            var strOperation = new StringOperations();

            //act
            var result = strOperation.IsPalindrome("esto no es un palindromo");
            //assert
            //como el metodo regresa un bool utilizamos TRUE
            Assert.False(result);
        }

        [Fact]
        public void RemoveWhitespace()
        {
            //arrange
            var strOperation = new StringOperations();

            //act
            var result = strOperation.RemoveWhitespace("anita lava la tina");
            //assert
            Assert.Equal( "anitalavalatina",result);
        }
    }
}
