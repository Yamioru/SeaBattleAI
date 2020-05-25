using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace CloseAISEABATTLE
{
    class Program
    {




        //ПОСТАВИТЬ ОДИНОЧНЫЙ КОРАБЛЬ
        public static void une(int kol,int M,int N,byte[,] pole,Random lol,int[] ones)
        {
            int ok, bok, sch = 0;
            while (sch<kol)
            {
                if (pole[ok=lol.Next(N),bok=lol.Next(M)]==0)
                {
                    ones[sch]=ok*10+bok;
                    pole[ok,bok]=1;
                    sch++;
                }
                for (int ej = 0;ej<N;ej++)
                {
                    for (int ij = 0;ij<M;ij++)
                    {
                        if (pole[ej,ij]==1)
                        {
                            if (ij<M-1)
                                if (pole[ej,ij+1]==0)
                                {
                                    pole[ej,ij+1]=3;
                                }
                            if (ij>0)
                                if (pole[ej,ij-1]==0)
                                {
                                    pole[ej,ij-1]=3;
                                }
                            if (ej<N-1)
                                if (pole[ej+1,ij]==0)
                                {
                                    pole[ej+1,ij]=3;
                                }
                            if (ej>0)
                                if (pole[ej-1,ij]==0)
                                {
                                    pole[ej-1,ij]=3;
                                }
                            //
                            if (ej<N-1&&ij<M-1)
                                if (pole[ej+1,ij+1]==0)
                                {
                                    pole[ej+1,ij+1]=3;
                                }
                            if (ej<N-1&&ij>0)
                                if (pole[ej+1,ij-1]==0)
                                {
                                    pole[ej+1,ij-1]=3;
                                }
                            if (ej>0&&ij<M-1)
                                if (pole[ej-1,ij+1]==0)
                                {
                                    pole[ej-1,ij+1]=3;
                                }
                            if (ej>0&&ij>0)
                                if (pole[ej-1,ij-1]==0)
                                {
                                    pole[ej-1,ij-1]=3;
                                }

                        }
                    }
                }
            }
        }
        //ПОСТАВИТЬ ДВОЙНОЙ КОРАБЛЬ
        public static void deux(int kol,int M,int N,byte[,] pole,Random lol,int[] dios)
        {
            int ok, bok, sch = 0;
            while (sch<kol)
            {
                if (pole[ok=lol.Next(N),bok=lol.Next(M)]==0)
                {

                    pole[ok,bok]=1;
                    dios[sch*2+0]=ok*10+bok;
                    int vector = lol.Next(4);
                    // Console.WriteLine(vector+" "+bok+" "+ok);
                    if (vector==0)
                    {

                        if (ok>0&&pole[ok-1,bok]==0)
                        {
                            pole[ok-1,bok]=2;
                            dios[sch*2+1]=(ok-1)*10+bok;
                            sch++;
                        }
                        else
                        {
                            if (ok<N-1&&pole[ok+1,bok]==0)
                            {

                                pole[ok+1,bok]=2;
                                dios[sch*2+1]=(ok+1)*10+bok;
                                sch++;
                            }
                            else
                            {
                                pole[ok,bok]=0;
                            }
                        }
                    }
                    //   Console.WriteLine(vector);
                    if (vector==1)
                    {
                        if (bok<M-1&&pole[ok,bok+1]==0)
                        {
                            pole[ok,bok+1]=2;
                            dios[sch*2+1]=ok*10+bok+1;
                            sch++;
                        }
                        else
                        {
                            if (bok>0&&pole[ok,bok-1]==0)
                            {

                                pole[ok,bok-1]=2;
                                dios[sch*2+1]=ok*10+bok-1;
                                sch++;
                            }
                            else
                            {
                                pole[ok,bok]=0;
                            }
                        }
                    }
                    //   Console.WriteLine(vector);
                    if (vector==2)
                    {
                        if (ok<N-1&&pole[ok+1,bok]==0)
                        {
                            pole[ok+1,bok]=2;

                            dios[sch*2+1]=(ok+1)*10+bok;
                            sch++;
                        }
                        else
                        {
                            if (ok>0&&pole[ok-1,bok]==0)
                            {

                                pole[ok-1,bok]=2;
                                dios[sch*2+1]=(ok-1)*10+bok;
                                sch++;
                            }
                            else
                            {
                                pole[ok,bok]=0;
                            }
                        }
                    }

                    //   Console.WriteLine(vector);
                    if (vector==3)
                    {
                        if (bok>0&&pole[ok,bok-1]==0)
                        {
                            pole[ok,bok-1]=2;
                            dios[sch*2+1]=ok*10+bok-1;
                            sch++;
                        }
                        else
                        {
                            if (bok<M-1&&pole[ok,bok+1]==0)
                            {
                                pole[ok,bok+1]=2;
                                dios[sch*2+1]=ok*10+bok+1;
                                sch++;
                            }
                            else
                            {
                                pole[ok,bok]=0;
                            }
                        }
                    }
                    //   Console.WriteLine(sch+"eto");
                }
                for (int ej = 0;ej<N;ej++)
                {
                    for (int ij = 0;ij<M;ij++)
                    {
                        if (pole[ej,ij]==1||pole[ej,ij]==2)
                        {
                            if (ij<M-1)
                                if (pole[ej,ij+1]==0)
                                {
                                    pole[ej,ij+1]=3;
                                }
                            if (ij>0)
                                if (pole[ej,ij-1]==0)
                                {
                                    pole[ej,ij-1]=3;
                                }
                            if (ej<N-1)
                                if (pole[ej+1,ij]==0)
                                {
                                    pole[ej+1,ij]=3;
                                }
                            if (ej>0)
                                if (pole[ej-1,ij]==0)
                                {
                                    pole[ej-1,ij]=3;
                                }
                            //
                            if (ej<N-1&&ij<M-1)
                                if (pole[ej+1,ij+1]==0)
                                {
                                    pole[ej+1,ij+1]=3;
                                }
                            if (ej<N-1&&ij>0)
                                if (pole[ej+1,ij-1]==0)
                                {
                                    pole[ej+1,ij-1]=3;
                                }
                            if (ej>0&&ij<M-1)
                                if (pole[ej-1,ij+1]==0)
                                {
                                    pole[ej-1,ij+1]=3;
                                }
                            if (ej>0&&ij>0)
                                if (pole[ej-1,ij-1]==0)
                                {
                                    pole[ej-1,ij-1]=3;
                                }

                        }
                    }
                }
            }
        }
        //ПОСТАВИТЬ ТРОЙНОЙ КОРАБЛЬ
        public static void trois(int kol,int M,int N,byte[,] pole,Random lol,int[] trias)
        {
            int ok, bok, sch = 0;
            while (sch<kol)
            {
                if (pole[ok=lol.Next(N),bok=lol.Next(M)]==0)
                {
                    trias[sch*3+0]=ok*10+bok;
                    pole[ok,bok]=1;
                    int vector = lol.Next(4);
                    //   Console.WriteLine(vector+" "+bok+" "+ok);
                    if (vector==0)
                    {

                        if (ok>1&&pole[ok-1,bok]==0&&pole[ok-2,bok]==0)
                        {
                            pole[ok-1,bok]=2;
                            pole[ok-2,bok]=2;
                            trias[sch*3+1]=(ok-1)*10+bok;
                            trias[sch*3+2]=(ok-2)*10+bok;
                            sch++;
                        }
                        else

                            pole[ok,bok]=0;

                    }
                    //Console.WriteLine(vector);
                    if (vector==1)
                    {
                        if (bok<M-2&&pole[ok,bok+1]==0&&pole[ok,bok+2]==0)
                        {
                            pole[ok,bok+1]=2;
                            pole[ok,bok+2]=2;
                            trias[sch*3+1]=ok*10+bok+1;
                            trias[sch*3+2]=ok*10+bok+2;
                            sch++;
                        }
                        else

                            pole[ok,bok]=0;

                    }
                    //Console.WriteLine(vector);
                    if (vector==2)
                    {
                        if (ok<N-2&&pole[ok+1,bok]==0&&pole[ok+2,bok]==0)
                        {
                            pole[ok+1,bok]=2;
                            pole[ok+2,bok]=2;
                            trias[sch*3+1]=(ok+1)*10+bok;
                            trias[sch*3+2]=(ok+2)*10+bok;
                            sch++;
                        }
                        else

                            pole[ok,bok]=0;

                    }
                    //Console.WriteLine(vector);
                    if (vector==3)
                    {
                        if (bok>1&&pole[ok,bok-1]==0&&pole[ok,bok-2]==0)
                        {
                            pole[ok,bok-1]=2;
                            pole[ok,bok-2]=2;
                            trias[sch*3+1]=ok*10+bok-1;
                            trias[sch*3+2]=ok*10+bok-2;
                            sch++;
                        }
                        else


                            pole[ok,bok]=0;

                    }
                    //WriteLine(sch+"eto");
                }
                for (int ej = 0;ej<N;ej++)
                {
                    for (int ij = 0;ij<M;ij++)
                    {
                        if (pole[ej,ij]==1||pole[ej,ij]==2)
                        {
                            if (ij<M-1)
                                if (pole[ej,ij+1]==0)
                                {
                                    pole[ej,ij+1]=3;
                                }
                            if (ij>0)
                                if (pole[ej,ij-1]==0)
                                {
                                    pole[ej,ij-1]=3;
                                }
                            if (ej<N-1)
                                if (pole[ej+1,ij]==0)
                                {
                                    pole[ej+1,ij]=3;
                                }
                            if (ej>0)
                                if (pole[ej-1,ij]==0)
                                {
                                    pole[ej-1,ij]=3;
                                }
                            //
                            if (ej<N-1&&ij<M-1)
                                if (pole[ej+1,ij+1]==0)
                                {
                                    pole[ej+1,ij+1]=3;
                                }
                            if (ej<N-1&&ij>0)
                                if (pole[ej+1,ij-1]==0)
                                {
                                    pole[ej+1,ij-1]=3;
                                }
                            if (ej>0&&ij<M-1)
                                if (pole[ej-1,ij+1]==0)
                                {
                                    pole[ej-1,ij+1]=3;
                                }
                            if (ej>0&&ij>0)
                                if (pole[ej-1,ij-1]==0)
                                {
                                    pole[ej-1,ij-1]=3;
                                }

                        }
                    }
                }
            }
        }
        //ПОСТАВИТЬ ЧЕТВЕРНОЙ КОРАБЛЬ
        public static void quatre(int kol,int M,int N,byte[,] pole,Random lol,int[] quatres)
        {
            int ok, bok, sch = 0;
            while (sch<kol)
            {
                if (pole[ok=lol.Next(N),bok=lol.Next(M)]==0)
                {
                    pole[ok,bok]=1;
                    quatres[0]=ok*10+bok;
                    int vector = lol.Next(4);
                    //Console.WriteLine(vector+" "+bok+" "+ok);
                    if (vector==0)
                    {

                        if (ok>2&&pole[ok-1,bok]==0&&pole[ok-2,bok]==0&&pole[ok-3,bok]==0)
                        {
                            pole[ok-1,bok]=2;
                            pole[ok-2,bok]=2;
                            pole[ok-3,bok]=2;
                            sch++;
                            quatres[1]=(ok-1)*10+bok;
                            quatres[2]=(ok-2)*10+bok;
                            quatres[3]=(ok-3)*10+bok;
                        }
                        else

                            pole[ok,bok]=0;

                    }
                    //Console.WriteLine(vector);
                    if (vector==1)
                    {
                        if (bok<M-3&&pole[ok,bok+1]==0&&pole[ok,bok+2]==0&&pole[ok,bok+3]==0)
                        {
                            pole[ok,bok+1]=2;
                            pole[ok,bok+2]=2;
                            pole[ok,bok+3]=2;
                            quatres[1]=ok*10+bok+1;
                            quatres[2]=ok*10+bok+2;
                            quatres[3]=ok*10+bok+3;
                            sch++;
                        }
                        else

                            pole[ok,bok]=0;

                    }
                    // Console.WriteLine(vector);
                    if (vector==2)
                    {
                        if (ok<N-3&&pole[ok+1,bok]==0&&pole[ok+2,bok]==0&&pole[ok+3,bok]==0)
                        {
                            pole[ok+1,bok]=2;
                            pole[ok+2,bok]=2;
                            pole[ok+3,bok]=2;
                            quatres[1]=(ok+1)*10+bok;
                            quatres[2]=(ok+2)*10+bok;
                            quatres[3]=(ok+3)*10+bok;
                            sch++;
                        }
                        else

                            pole[ok,bok]=0;

                    }
                    //  Console.WriteLine(vector);
                    if (vector==3)
                    {
                        if (bok>2&&pole[ok,bok-1]==0&&pole[ok,bok-2]==0&&pole[ok,bok-3]==0)
                        {
                            pole[ok,bok-1]=2;
                            pole[ok,bok-2]=2;
                            pole[ok,bok-3]=2;
                            quatres[1]=ok*10+bok-1;
                            quatres[2]=ok*10+bok-2;
                            quatres[3]=ok*10+bok-3;
                            sch++;
                        }
                        else


                            pole[ok,bok]=0;

                    }
                    //  Console.WriteLine(sch+"eto");
                }
                for (int ej = 0;ej<N;ej++)
                {
                    for (int ij = 0;ij<M;ij++)
                    {
                        if (pole[ej,ij]==1||pole[ej,ij]==2)
                        {
                            if (ij<M-1)
                                if (pole[ej,ij+1]==0)
                                {
                                    pole[ej,ij+1]=3;
                                }
                            if (ij>0)
                                if (pole[ej,ij-1]==0)
                                {
                                    pole[ej,ij-1]=3;
                                }
                            if (ej<N-1)
                                if (pole[ej+1,ij]==0)
                                {
                                    pole[ej+1,ij]=3;
                                }
                            if (ej>0)
                                if (pole[ej-1,ij]==0)
                                {
                                    pole[ej-1,ij]=3;
                                }
                            //
                            if (ej<N-1&&ij<M-1)
                                if (pole[ej+1,ij+1]==0)
                                {
                                    pole[ej+1,ij+1]=3;
                                }
                            if (ej<N-1&&ij>0)
                                if (pole[ej+1,ij-1]==0)
                                {
                                    pole[ej+1,ij-1]=3;
                                }
                            if (ej>0&&ij<M-1)
                                if (pole[ej-1,ij+1]==0)
                                {
                                    pole[ej-1,ij+1]=3;
                                }
                            if (ej>0&&ij>0)
                                if (pole[ej-1,ij-1]==0)
                                {
                                    pole[ej-1,ij-1]=3;
                                }

                        }
                    }
                }
            }
        }


        public static void Main()
        {
           
            //Za_menya.osnova();       
            int[] quatres = new int[4];
            int[] trias = new int[6];
            int[] dios = new int[6];
            int[] ones = new int[4];
            Random lol = new Random();
            int M = 10, N = 10;
            byte[,] polevraga = new byte[N,M];

            byte[,] pole = new byte[N,M];
            int ku = 0;
            int min = 100;
            int max = 0;
            while (ku<10000000)
            {
                for (int i = 0;i<10;i++)
                    for (int j = 0;j<10;j++)
                        polevraga[i,j]=0;
                for (int i = 0;i<10;i++)
                    for (int j = 0;j<10;j++)
                        pole[i,j]=7;
                quatre(1,M,N,polevraga,lol,quatres);
                trois(2,M,N,polevraga,lol,trias);
                deux(3,M,N,polevraga,lol,dios);
                une(4,M,N,polevraga,lol,ones);
               
                bool end = true;
                int[] hit = new int[4];
                int[] miss = new int[4];
                int[] counthit = new int[] { 0 };
                int[] ubitovidov = new int[4] { 0,0,0,0 };
                Za_menya.perviy=true;
                int hodi = 0;
                string hod;
                int hod_int = 0;
                bool flag_popal = false;
                bool[] popalDetect= new bool[1];
                popalDetect[0]=false;
                Console.WriteLine("   АБВГДЕЖЗИК");
                for (int intt = 0;intt<10;intt++)
                {
                    if(intt<9)Console.Write(intt+1+"  ");
                    else Console.Write(intt+1+" ");
                    for (int jntt = 0;jntt<10;jntt++)
                    {
                        if (polevraga[intt,jntt]==1||polevraga[intt,jntt]==2) Console.Write("■");
                        else Console.Write("¤");
                    }
                    Console.WriteLine();
                }
                
                Console.Clear();
                while (end)
                {
                    end=delat(pole,ones,dios,trias,quatres,hit,miss,polevraga,counthit,ubitovidov,popalDetect);
                    if(!popalDetect[0])
                    while (true)
                    {
                        hod=Console.ReadLine();
                        if (hod.ToLower().Contains("а")) hod_int=0;
                        else if (hod.ToLower().Contains("б")) hod_int=1;
                        else if (hod.ToLower().Contains("в")) hod_int=2;
                        else if (hod.ToLower().Contains("г")) hod_int=3;
                        else if (hod.ToLower().Contains("д")) hod_int=4;
                        else if (hod.ToLower().Contains("е")) hod_int=5;
                        else if (hod.ToLower().Contains("ж")) hod_int=6;
                        else if (hod.ToLower().Contains("з")) hod_int=7;
                        else if (hod.ToLower().Contains("и")) hod_int=8;
                        else if (hod.ToLower().Contains("к")) hod_int=9;
                        else
                        {

                            Console.WriteLine("Не туда воюешь!");
                            continue;
                        }
                        if (hod.Contains("10")) hod_int+=90;
                        else if (hod.Contains("2")) hod_int+=10;
                        else if (hod.Contains("3")) hod_int+=20;
                        else if (hod.Contains("4")) hod_int+=30;
                        else if (hod.Contains("5")) hod_int+=40;
                        else if (hod.Contains("6")) hod_int+=50;
                        else if (hod.Contains("7")) hod_int+=60;
                        else if (hod.Contains("8")) hod_int+=70;
                        else if (hod.Contains("9")) hod_int+=80;
                        else if (hod.Contains("1"));
                        else
                        {
                            Console.WriteLine("Не туда воюешь!");
                            continue;
                        }


                        hodi++;
                        int Iva = hod_int/10;
                        int Java = hod_int-Iva*10;
                        if (polevraga[Iva,Java]!=1&&polevraga[Iva,Java]!=2)
                        {
                            Console.WriteLine("Мимо");
                            flag_popal=true;
                        }
                        if (polevraga[Iva,Java]==13||polevraga[Iva,Java]==11)
                        {
                            Console.WriteLine("Уже стрелял");
                            
                        }
                        if (hod_int==ones[0]||hod_int==ones[1]||hod_int==ones[2]||hod_int==ones[3])
                        {
                            polevraga[Iva,Java]=13;
                            Console.WriteLine("Убил");
                            continue;
                        }
                        if (hod_int==dios[0]||hod_int==dios[1]||hod_int==dios[2]||hod_int==dios[3]||hod_int==dios[4]||hod_int==dios[5])
                        {
                            if (hod_int==dios[0])
                            {
                                int Iva2 = dios[1]/10;
                                int Java2 = dios[1]-Iva2*10;
                                if (polevraga[Iva2,Java2]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    continue;
                                }
                                else if (polevraga[Iva2,Java2]!=11)
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                            if (hod_int==dios[1])
                            {
                                int Iva2 = dios[0]/10;
                                int Java2 = dios[0]-Iva2*10;
                                if (polevraga[Iva2,Java2]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    continue;
                                }
                                else if (polevraga[Iva2,Java2]!=11)
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                            if (hod_int==dios[2])
                            {
                                int Iva2 = dios[3]/10;
                                int Java2 = dios[3]-Iva2*10;
                                if (polevraga[Iva2,Java2]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    continue;
                                }
                                else if (polevraga[Iva2,Java2]!=11)
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                            if (hod_int==dios[3])
                            {
                                int Iva2 = dios[2]/10;
                                int Java2 = dios[2]-Iva2*10;
                                if (polevraga[Iva2,Java2]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    continue;
                                }
                                else if (polevraga[Iva2,Java2]!=11)
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                            if (hod_int==dios[4])
                            {
                                int Iva2 = dios[5]/10;
                                int Java2 = dios[5]-Iva2*10;
                                if (polevraga[Iva2,Java2]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    continue;
                                }
                                else if (polevraga[Iva2,Java2]!=11)
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                            if (hod_int==dios[5])
                            {
                                int Iva2 = dios[4]/10;
                                int Java2 = dios[4]-Iva2*10;
                                if (polevraga[Iva2,Java2]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    continue;
                                }
                                else if (polevraga[Iva2,Java2]!=11)
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                        }
                        if (hod_int==trias[0]||hod_int==trias[1]||hod_int==trias[2]||hod_int==trias[3]||hod_int==trias[4]||hod_int==trias[5])
                        {
                            if (hod_int==trias[0])
                            {
                                int Iva2 = trias[1]/10;
                                int Java2 = trias[1]-Iva2*10;
                                int Iva3 = trias[2]/10;
                                int Java3 = trias[2]-Iva3*10;

                                if (polevraga[Iva2,Java2]==11&&polevraga[Iva3,Java3]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    polevraga[Iva3,Java3]=13;
                                    continue;
                                }
                                else
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                            if (hod_int==trias[1])
                            {
                                int Iva2 = trias[0]/10;
                                int Java2 = trias[0]-Iva2*10;
                                int Iva3 = trias[2]/10;
                                int Java3 = trias[2]-Iva3*10;

                                if (polevraga[Iva2,Java2]==11&&polevraga[Iva3,Java3]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    polevraga[Iva3,Java3]=13;
                                    continue;
                                }
                                else
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                            if (hod_int==trias[2])
                            {
                                int Iva2 = trias[1]/10;
                                int Java2 = trias[1]-Iva2*10;
                                int Iva3 = trias[0]/10;
                                int Java3 = trias[0]-Iva3*10;

                                if (polevraga[Iva2,Java2]==11&&polevraga[Iva3,Java3]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    polevraga[Iva3,Java3]=13;
                                    continue;
                                }
                                else
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                            if (hod_int==trias[3])
                            {
                                int Iva2 = trias[4]/10;
                                int Java2 = trias[4]-Iva2*10;
                                int Iva3 = trias[5]/10;
                                int Java3 = trias[5]-Iva3*10;

                                if (polevraga[Iva2,Java2]==11&&polevraga[Iva3,Java3]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    polevraga[Iva3,Java3]=13;
                                    continue;
                                }
                                else
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                            if (hod_int==trias[4])
                            {
                                int Iva2 = trias[3]/10;
                                int Java2 = trias[3]-Iva2*10;
                                int Iva3 = trias[5]/10;
                                int Java3 = trias[5]-Iva3*10;

                                if (polevraga[Iva2,Java2]==11&&polevraga[Iva3,Java3]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    polevraga[Iva3,Java3]=13;
                                    continue;
                                }
                                else
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                            if (hod_int==trias[5])
                            {
                                int Iva2 = trias[4]/10;
                                int Java2 = trias[4]-Iva2*10;
                                int Iva3 = trias[3]/10;
                                int Java3 = trias[3]-Iva3*10;

                                if (polevraga[Iva2,Java2]==11&&polevraga[Iva3,Java3]==11)
                                {
                                    Console.WriteLine("Убил");
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    polevraga[Iva3,Java3]=13;
                                    continue;
                                }
                                else
                                {
                                    Console.WriteLine("Попал");
                                    polevraga[Iva,Java]=11;

                                    continue;
                                }
                            }
                        }
                        if (hod_int==quatres[0]||hod_int==quatres[1]||hod_int==quatres[2]||hod_int==quatres[3])
                        {
                            if (hod_int==quatres[0])
                            {
                                int Iva2 = quatres[1]/10;
                                int Java2 = quatres[1]-Iva2*10;
                                int Iva3 = quatres[2]/10;
                                int Java3 = quatres[2]-Iva3*10;
                                int Iva4 = quatres[3]/10;
                                int Java4 = quatres[3]-Iva4*10;

                                if (polevraga[Iva2,Java2]==11&&polevraga[Iva3,Java3]==11&&polevraga[Iva4,Java4]==11)
                                {
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    polevraga[Iva3,Java3]=13;
                                    polevraga[Iva4,Java4]=13;

                                    Console.WriteLine("Убил");
                                    continue;
                                }
                                else
                                {
                                    polevraga[Iva,Java]=11;


                                    Console.WriteLine("Попал");
                                    continue;
                                }
                            }
                            if (hod_int==quatres[1])
                            {
                                int Iva2 = quatres[0]/10;
                                int Java2 = quatres[0]-Iva2*10;
                                int Iva3 = quatres[2]/10;
                                int Java3 = quatres[2]-Iva3*10;
                                int Iva4 = quatres[3]/10;
                                int Java4 = quatres[3]-Iva4*10;

                                if (polevraga[Iva2,Java2]==11&&polevraga[Iva3,Java3]==11&&polevraga[Iva4,Java4]==11)
                                {
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    polevraga[Iva3,Java3]=13;
                                    polevraga[Iva4,Java4]=13;

                                    Console.WriteLine("Убил");
                                    continue;
                                }
                                else
                                {
                                    polevraga[Iva,Java]=11;


                                    Console.WriteLine("Попал");
                                    continue;
                                }
                            }
                            if (hod_int==quatres[2])
                            {
                                int Iva2 = quatres[1]/10;
                                int Java2 = quatres[1]-Iva2*10;
                                int Iva3 = quatres[0]/10;
                                int Java3 = quatres[0]-Iva3*10;
                                int Iva4 = quatres[3]/10;
                                int Java4 = quatres[3]-Iva4*10;

                                if (polevraga[Iva2,Java2]==11&&polevraga[Iva3,Java3]==11&&polevraga[Iva4,Java4]==11)
                                {
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    polevraga[Iva3,Java3]=13;
                                    polevraga[Iva4,Java4]=13;

                                    Console.WriteLine("Убил");
                                    continue;
                                }
                                else
                                {
                                    polevraga[Iva,Java]=11;


                                    Console.WriteLine("Попал");
                                    continue;
                                }
                            }
                            if (hod_int==quatres[3])
                            {
                                int Iva2 = quatres[1]/10;
                                int Java2 = quatres[1]-Iva2*10;
                                int Iva3 = quatres[2]/10;
                                int Java3 = quatres[2]-Iva3*10;
                                int Iva4 = quatres[0]/10;
                                int Java4 = quatres[0]-Iva4*10;

                                if (polevraga[Iva2,Java2]==11&&polevraga[Iva3,Java3]==11&&polevraga[Iva4,Java4]==11)
                                {
                                    polevraga[Iva,Java]=13;
                                    polevraga[Iva2,Java2]=13;
                                    polevraga[Iva3,Java3]=13;
                                    polevraga[Iva4,Java4]=13;

                                    Console.WriteLine("Убил");
                                    continue;
                                }
                                else
                                {
                                    polevraga[Iva,Java]=11;


                                    Console.WriteLine("Попал");
                                    continue;
                                }
                            }
                        }

                        break;
                    }

                }
                if (min>hodi) min=hodi;
                if (max<hodi) max=hodi;
         //       Za_menya.dopudal();
          //      Za_menya.dob();
                
                

                ku++;

            }
            Console.WriteLine(min+"wot i vse"+max);
            Console.ReadLine();
        }
        
        public static bool delat(byte[,] pole,int[] ones,int[] dios,int[] trias,int[] quatres,int[] hit,int[] miss,byte[,] polevraga,int[] counthit,int[] ubitovidov,bool[] popalDetect)
        {
            decimal[] effect = new decimal[100];
            int M = 10, N = 10;
            bool end = true;
            int ej = 0;
            bool allkill = false;

            int[] whatkletki = new int[4];
            int[] iji = new int[4] { -2,-2,-2,-2 };
            int[] jij = new int[4] { -2,-2,-2,-2 };

            int put;

            ej++;
            allkill=true;
            for (int i = 0;i<10;i++)
            {
                for (int j = 0;j<10;j++)
                {
                    if (pole[i,j]==5) { allkill=false; break; }

                }
            }
            put=take(allkill,pole,effect,iji,jij,counthit,hit,miss,whatkletki,ubitovidov);

            end=Za_menya.bei(pole,put,effect,iji,jij,counthit,hit,miss,whatkletki,polevraga,ones,dios,trias,quatres,ubitovidov,popalDetect);

            return end;
        }

        public static void takeisfile(bool flag,byte[,] pole,decimal[] effect,int[] hit = null,int[] miss = null,int[] counthit = null,int[] whatkletki = null,int[] ubitovidov = null)
        {

            string Sefe = null;
            string[] one = null;

            if (flag)
            {
                if (false &&ubitovidov[1]==3&&ubitovidov[2]==2&&ubitovidov[3]==1)
                {


                    string find = "";
                    int dop_i = 0;
                    int dop_j = 0;
                    for (int i = 0;i<100;i++)
                    {
                        dop_i=i/10;
                        dop_j=i-dop_i*10;
                        if (pole[dop_i,dop_j]==7)
                            find+=i+"!";
                    }
                    find+="|";
                    string[] efemas = new string[100];
                    bool onse = true;
                    int dop_counter = 0;
                    using (var sr = new StreamReader(new BufferedStream(File.OpenRead(@"e.txt"),5*1024*1024)))
                    {

                        while ((Sefe=sr.ReadLine())!=null)
                        {
                            one=Sefe.Split('|');
                            if (Sefe.StartsWith(find))
                            {
                                onse=false;
                                efemas=one[1].Split('!');
                                for (int i = 0;i<100;i++)
                                {
                                    dop_i=i/10;
                                    dop_j=i-dop_i*10;
                                    if (pole[dop_i,dop_j]==7)
                                    {
                                        effect[i]=Convert.ToDecimal(efemas[dop_counter]);
                                        dop_counter++;
                                    }
                                    else effect[i]=-9;
                                }

                            }
                        }
                    }
                    if (onse)
                    {
                        for (int i = 0;i<100;i++)
                        {
                            int ij = i/10;
                            int ji = i-ij*10;
                            if (pole[ij,ji]!=7) effect[i]=-9;
                            else effect[i]=9;
                        }
                    }
                }
                else
                {




                    for (int i = 0;i<100;i++)
                    {
                        int ij = i/10;
                        int ji = i-ij*10;
                        if (pole[ij,ji]!=7) effect[i]=-9;
                        else effect[i]=9;
                    }
                }

            }






            //если не все обнаруженные коробли убиты
            else
            {//сдесь все заменить

                if (counthit[0]==1)
                {

                    for (int i = 0;i<4;i++) effect[i]=9;
                }
                else
                {

                    for (int i = 0;i<2;i++) effect[i]=9;
                }



            }



        }
        public static int take(bool allkill,byte[,] pole,decimal[] effect,int[] iji,int[] jij,int[] counthit,int[] hit,int[] miss,int[] whatkletki,int[] ubitovidov)
        {
            if (allkill)
            {

                takeisfile(true,pole,effect,hit,miss,null,null,ubitovidov);
                counthit[0]=0;
               

                return 1;

            }
            else
            {
                //тут сделать как takequat


                takeinfpol(pole,counthit,whatkletki,iji,jij);
                takeisfile(false,pole,effect,hit,miss,counthit);
                if (counthit[0]==1) return 2;
                else return 3;

            }
        }

        public static void takeinfpol(byte[,] pole,int[] counthit,int[] whatkletki,int[] iji,int[] jij)
        {
            int ij = 0, ji = 0;
            counthit[0]=0;
            for (int i = 0;i<10;i++)
            {
                for (int j = 0;j<10;j++)
                {
                    if (pole[i,j]==5)
                    {
                        ij=i;
                        ji=j;
                        counthit[0]++;
                    }
                }

            }
            if (counthit[0]==1)
            {
                if (ij==0)
                {
                    whatkletki[0]=2;
                    jij[0]=-1; iji[0]=-1;
                }

                if (ij==9)
                {
                    whatkletki[2]=2;
                    jij[2]=-1; iji[2]=-1;
                }
                if (ji==0)
                {
                    whatkletki[3]=2;
                    jij[3]=-1; iji[3]=-1;
                }
                if (ji==9)
                {
                    whatkletki[1]=2;
                    jij[1]=-1; iji[1]=-1;

                }
                if (ij>0)
                {
                    if (pole[ij-1,ji]==6) { whatkletki[0]=1; jij[0]=ji; iji[0]=ij-1; }
                    if (pole[ij-1,ji]==7||pole[ij-1,ji]==9) { whatkletki[0]=0; jij[0]=ji; iji[0]=ij-1; }

                }
                if (ij<9)
                {
                    if (pole[ij+1,ji]==6) { whatkletki[2]=1; jij[2]=ji; iji[2]=ij+1; }
                    if (pole[ij+1,ji]==7||pole[ij+1,ji]==9)
                    {
                        whatkletki[2]=0; jij[2]=ji; iji[2]=ij+1;
                    }

                }
                if (ji>0)
                {
                    if (pole[ij,ji-1]==6) { whatkletki[3]=1; jij[3]=ji-1; iji[3]=ij; }
                    if (pole[ij,ji-1]==7||pole[ij,ji-1]==9) { whatkletki[3]=0; jij[3]=ji-1; iji[3]=ij; }

                }
                if (ji<9)
                {
                    if (pole[ij,ji+1]==6) { whatkletki[1]=1; jij[1]=ji+1; iji[1]=ij; }
                    if (pole[ij,ji+1]==7||pole[ij,ji+1]==9) { whatkletki[1]=0; jij[1]=ji+1; iji[1]=ij; }

                }


            }
            else
            {
                if (ji<8)
                    if (pole[ij,ji+1]==5&&pole[ij,ji+2]==5)
                    {
                        if (ji+3>9)
                        {
                            whatkletki[0]=2;
                            jij[0]=-1;
                            iji[0]=-1;
                        }
                        if (ji-1<0)
                        {
                            whatkletki[1]=2;
                            jij[1]=-1;
                            iji[1]=-1;
                        }

                        if (ji-1>-1)
                        {

                            if (pole[ij,ji-1]==6) { whatkletki[1]=1; jij[1]=ji-1; iji[1]=ij; }
                            if (pole[ij,ji-1]==7||pole[ij,ji-1]==9) { whatkletki[1]=0; jij[1]=ji-1; iji[1]=ij; }
                        }
                        if (ji+3<10)
                        {
                            if (pole[ij,ji+3]==6) { whatkletki[0]=1; jij[0]=ji+3; iji[0]=ij; }
                            if (pole[ij,ji+3]==7||pole[ij,ji+3]==9) { whatkletki[0]=0; jij[0]=ji+3; iji[0]=ij; }

                        }


                    }
                if (ji<9&&ji>0)
                    if (pole[ij,ji+1]==5&&pole[ij,ji-1]==5)
                    {

                        if (ji+2>9)
                        {
                            whatkletki[0]=2;
                            jij[0]=-1; iji[0]=-1;
                        }
                        if (ji-2<0)
                        {
                            whatkletki[1]=2;
                            jij[1]=-1; iji[1]=-1;
                        }

                        if (ji-2>-1)
                        {

                            if (pole[ij,ji-2]==6) { whatkletki[1]=1; jij[1]=ji-2; iji[1]=ij; }
                            if (pole[ij,ji-2]==7||pole[ij,ji-2]==9) { whatkletki[1]=0; jij[1]=ji-2; iji[1]=ij; }
                        }
                        if (ji+2<10)
                        {
                            if (pole[ij,ji+2]==6) { whatkletki[0]=1; jij[0]=ji+2; iji[0]=ij; }
                            if (pole[ij,ji+2]==7||pole[ij,ji+2]==9) { whatkletki[0]=0; jij[0]=ji+2; iji[0]=ij; }
                        }
                    }
                if (ij<8)
                    if (pole[ij+1,ji]==5&&pole[ij+2,ji]==5)
                    {

                        if (ij+3>9)
                        {
                            whatkletki[1]=2;
                            jij[1]=-1; iji[1]=-1;
                        }
                        if (ij-1<0)
                        {
                            whatkletki[0]=2;
                            jij[0]=-1; iji[0]=-1;
                        }

                        if (ij-1>-1)
                        {

                            if (pole[ij-1,ji]==6) { whatkletki[0]=1; jij[0]=ji; iji[0]=ij-1; }
                            if (pole[ij-1,ji]==7||pole[ij-1,ji]==9) { whatkletki[0]=0; jij[0]=ji; iji[0]=ij-1; }
                        }
                        if (ij+3<10)
                        {
                            if (pole[ij+3,ji]==6) { whatkletki[1]=1; jij[1]=ji; iji[1]=ij+3; }
                            if (pole[ij+3,ji]==7||pole[ij+3,ji]==9) { whatkletki[1]=0; jij[1]=ji; iji[1]=ij+3; }

                        }

                    }
                if (ij<9&&ij>0)
                    if (pole[ij+1,ji]==5&&pole[ij-1,ji]==5)
                    {
                        if (ij+2>9)
                        {
                            whatkletki[1]=2;
                            jij[1]=-1; iji[1]=-1;
                        }
                        if (ij-2<0)
                        {
                            whatkletki[0]=2;
                            jij[0]=-1; iji[0]=-1;
                        }

                        if (ij-1>-1)
                        {

                            if (pole[ij-1,ji]==6) { whatkletki[0]=1; jij[0]=ji; iji[0]=ij-2; }
                            if (pole[ij-1,ji]==7||pole[ij-1,ji]==9) { whatkletki[0]=0; jij[0]=ji; iji[0]=ij-2; }
                        }
                        if (ij+2<10)
                        {
                            if (pole[ij+2,ji]==6) { whatkletki[1]=1; jij[1]=ji; iji[1]=ij+2; }
                            if (pole[ij+2,ji]==7||pole[ij+2,ji]==9) { whatkletki[1]=0; jij[1]=ji; iji[1]=ij+2; }

                        }
                    }
                if (ji>1)
                    if (pole[ij,ji-1]==5&&pole[ij,ji-2]==5)
                    {
                        if (ji-3<0)
                        {
                            whatkletki[0]=2;
                            jij[0]=-1; iji[0]=-1;
                        }
                        if (ji+1>9)
                        {
                            whatkletki[1]=2;
                            jij[1]=-1; iji[1]=-1;
                        }

                        if (ji+1<10)
                        {

                            if (pole[ij,ji+1]==6) { whatkletki[0]=1; jij[0]=ji+1; iji[0]=ij; }
                            if (pole[ij,ji+1]==7||pole[ij,ji+1]==9) { whatkletki[0]=0; jij[0]=ji+1; iji[0]=ij; }
                        }
                        if (ji-3>-1)
                        {
                            if (pole[ij,ji-3]==6) { whatkletki[1]=1; jij[1]=ji-3; iji[1]=ij; }
                            if (pole[ij,ji-3]==7||pole[ij,ji-3]==9) { whatkletki[1]=0; jij[1]=ji-3; iji[1]=ij; }

                        }
                    }
                if (ij>1)
                    if (pole[ij-1,ji]==5&&pole[ij-2,ji]==5)
                    {
                        if (ij-3<0)
                        {
                            whatkletki[0]=2;
                            jij[0]=-1; iji[0]=-1;
                        }
                        if (ij+1>9)
                        {
                            whatkletki[1]=2;
                            jij[1]=-1; iji[1]=-1;
                        }

                        if (ij-3>-1)
                        {
                            if (pole[ij-3,ji]==6) { whatkletki[0]=1; jij[0]=ji; iji[0]=ij-3; }
                            if (pole[ij-3,ji]==7||pole[ij-3,ji]==9) { whatkletki[0]=0; jij[0]=ji; iji[0]=ij-3; }

                        }
                        if (ij+1<10)
                        {

                            if (pole[ij+1,ji]==6) { whatkletki[1]=1; jij[1]=ji; iji[1]=ij+1; }
                            if (pole[ij+1,ji]==7||pole[ij+1,ji]==9) { whatkletki[1]=0; jij[1]=ji; iji[1]=ij+1; }
                        }
                    }
                if (counthit[0]==2)
                {
                    if (ji<9)
                        if (pole[ij,ji+1]==5)
                        {
                            if (ji+2>9)
                            {
                                whatkletki[0]=2;
                                jij[0]=-1; iji[0]=-1;
                            }
                            if (ji-1<0)
                            {
                                whatkletki[1]=2;
                                jij[1]=-1; iji[1]=-1;
                            }

                            if (ji+2<10)
                            {
                                if (pole[ij,ji+2]==6) { whatkletki[0]=1; jij[0]=ji+2; iji[0]=ij; }
                                if (pole[ij,ji+2]==7||pole[ij,ji+2]==9) { whatkletki[0]=0; jij[0]=ji+2; iji[0]=ij; }

                            }
                            if (ji-1>-1)
                            {

                                if (pole[ij,ji-1]==6) { whatkletki[1]=1; jij[1]=ji-1; iji[1]=ij; }
                                if (pole[ij,ji-1]==7||pole[ij,ji-1]==9) { whatkletki[1]=0; jij[1]=ji-1; iji[1]=ij; }
                            }
                        }
                    if (ji>0)
                        if (pole[ij,ji-1]==5)
                        {
                            if (ji-2<0)
                            {
                                whatkletki[0]=2;
                                jij[0]=-1; iji[0]=-1;
                            }
                            if (ji+1>9)
                            {
                                whatkletki[1]=2;
                                jij[1]=-1; iji[1]=-1;
                            }

                            if (ji+1<10)
                            {

                                if (pole[ij,ji+1]==6) { whatkletki[0]=1; jij[0]=ji+1; iji[0]=ij; }
                                if (pole[ij,ji+1]==7||pole[ij,ji+1]==9) { whatkletki[0]=0; jij[0]=ji+1; iji[0]=ij; }
                            }
                            if (ji-2>-1)
                            {
                                if (pole[ij,ji-2]==6) { whatkletki[1]=1; jij[1]=ji-2; iji[1]=ij; }
                                if (pole[ij,ji-2]==7||pole[ij,ji-2]==9) { whatkletki[1]=0; jij[1]=ji-2; iji[1]=ij; }

                            }
                        }
                    if (ij<9)
                        if (pole[ij+1,ji]==5)
                        {
                            if (ij+2>9)
                            {
                                whatkletki[1]=2;
                                jij[1]=-1; iji[1]=-1;
                            }
                            if (ij-1<0)
                            {
                                whatkletki[0]=2;
                                jij[0]=-1; iji[0]=-1;
                            }

                            if (ij-1>-1)
                            {

                                if (pole[ij-1,ji]==6) { whatkletki[0]=1; jij[0]=ji; iji[0]=ij-1; }
                                if (pole[ij-1,ji]==7||pole[ij-1,ji]==9) { whatkletki[0]=0; jij[0]=ji; iji[0]=ij-1; }
                            }
                            if (ij+2<10)
                            {
                                if (pole[ij+2,ji]==6) { whatkletki[1]=1; jij[1]=ji; iji[1]=ij+2; }
                                if (pole[ij+2,ji]==7||pole[ij+2,ji]==9) { whatkletki[1]=0; jij[1]=ji; iji[1]=ij+2; }

                            }
                        }
                    if (ij>0)
                        if (pole[ij-1,ji]==5)
                        {
                            if (ij-2<0)
                            {
                                whatkletki[0]=2;
                                jij[0]=-1; iji[0]=-1;
                            }
                            if (ij+1>9)
                            {
                                whatkletki[1]=2;
                                jij[1]=-1; iji[1]=-1;
                            }

                            if (ij-2>-1)
                            {
                                if (pole[ij-2,ji]==6) { whatkletki[0]=1; jij[0]=ji; iji[0]=ij-2; }
                                if (pole[ij-2,ji]==7||pole[ij-2,ji]==9) { whatkletki[0]=0; jij[0]=ji; iji[0]=ij-2; }

                            }
                            if (ij+1<10)
                            {

                                if (pole[ij+1,ji]==6) { whatkletki[1]=1; jij[1]=ji; iji[1]=ij+1; }
                                if (pole[ij+1,ji]==7||pole[ij+1,ji]==9) { whatkletki[1]=0; jij[1]=ji; iji[1]=ij+1; }
                            }
                        }
                }
            }

        }
    }
}

