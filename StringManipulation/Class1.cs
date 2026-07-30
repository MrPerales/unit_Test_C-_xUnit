using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace StringManipulation
{
    internal class Class1
    {
        public DataTable LecturaTexto(string path , char delimeter) {

            try { 
            
                DataTable dt = new DataTable();
                char demlimiter_ = delimeter;
                LecturaTextoLinea lptr= new LecturaTextoLinea();
                int seccionCounter = 0;
                Boolean colum = false;
                DataTable row;


                while (!lptr.finalStream)
                {
                    string[] srcLine = lptr.Bloque();
                    for ( int i=0; i< srcLine.Length; i++) {
                        
                        string theline=srcLine[i];
                        if (!string.IsNullOrEmpty(theline)) {
                            if (colum = false) {
                                strArray= theline.Split(demlimiter_);
                                for ( int cCnt=1; cCnt <= strAray.length + 3; cCnt++)
                                {
                                    dt.Columns.Add("colum" + cCnt.ToString("D" + 4.ToString()));


                                } 
                                colum = true;
                            
                            }
                            theline = Tools.cls_Generales.EliminarCaracteresRaros(theline);
                            if (theline.Contains(System.Enviroment.NewLine))
                            {
                                string[] sresrult = Regex.Split(theline, System.Envirement.NewLine, RegexOptions.ignoreCase);
                                foreach ( string line in sresrult)
                                {
                                    if (Regex.IsMatch(line, @"[a-zA-z9-9.]"))
                                    {
                                        row = dt.NewRow();
                                        row.ItemArray= line.Split(demlimiter_);
                                        dt.Rows.Add(row);
                                        row= null;
                                    }
                                }
                            
                            } else {

                                if (Regex.IsMatch(line, @"[a-zA-z9-9.]"))
                                {
                                    row = dt.NewRow();
                                    row.ItemArray = line.Split(demlimiter_);
                                    dt.Rows.Add(row);
                                    row = null;
                                }


                            }


                        }
                    
                    }
                
                
                }           
            
            } catch (Exception ex) { }
        }
    }



public void commerce()
        {
            try { 
                
                DataTable dt = new DataTable();

                EstructuraJ[] padre = new EstructuraJ[100];

                string strWriteFile = "";
                string strcarta = "";
                string strcarta_ant = "";
                dt = LecturaTexto(path, ',');
                using (StreamWriter outfile= new StreamWriter("Cartas.txt")) {


                    strWriteFile = String.Format("{0}\t{1}\t{2}"
                        ,"titulo1"
                        ,"titulo2"
                        ,"titulo3"
                        );
                    outfile.WriteLine( strWriteFile );

                    foreach (DataRow row in dt.Rows)
                    {
                        for (int k =0;k<100;k++)
                        {
                            padre[k].titulo1 = "";
                            padre[k].titulo2 = "";
                            padre[k].titulo3 = "";

                        }


                        strWriteFile= String.Format("{0}\t{1}\t{2}"
                        , padre[algo].titulo1
                        , padre[algo].titulo1
                        ,padre[algo].titulo1
                        
                        );
                    }
                


                
                }
                       
            }catch { }
        }













        public void otroMetodo()
        {
            try
            {

                DataTable dt = new DataTable();
                int nivel;

                string strWriteFile = "";
                string strcarta = "";
                string strcarta_ant = "";
                Estructura[] padre = new Estructura[100];

                dt = Lectura_Texto(path, ',');

                using (StreamWriter outfile = new StreamWriter("Cartas.txt"))
                {


                    strWriteFile = String.Format("{0}\t{1}\t{2}"
                        , "titulo1"
                        , "titulo2"
                        , "titulo3"
                        );
                    outfile.WriteLine(strWriteFile);

                    foreach (DataRow row in dt.Rows)
                    {
                        string[] niveles = row[0].ToString().Split(',');
                        if (niveles.Count() > 1) ;
                        bool result = Int32.TryParse(niveles[niveles.Length - 1] ,out nivel);
                        if (result)
                        {
                            if (nivel == 84)
                            {
                                strcarta=row[1].ToString();
                                for(int k = 0; k < 100; k++)
                                {
                                    padre[k].titulo1 = "";
                                    padre[k].titulo2 = "";
                                    padre[k].titulo3 = "";
                                }
                            }
                        }


                    }
                }
