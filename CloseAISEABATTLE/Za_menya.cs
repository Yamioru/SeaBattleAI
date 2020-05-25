using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloseAISEABATTLE
{
    class Za_menya
    {
        static public int cicl = 0;
        static public string[] zapis = new string[10000];
        static public bool perviy = false;

        public static void pereschet(int[] koef,byte[,] pole,int[] ubitovidov)
        {
            for (int i = 0;i<100;i++)
            {
                koef[i]=4-ubitovidov[0];
                int ij = i/10;
                int ji = i-ij*10;
                if (ij>0)
                {
                    if (pole[ij-1,ji]==7)
                    {
                        koef[i]+=3-ubitovidov[1];
                        if (ij>1)
                        {
                            if (pole[ij-2,ji]==7)
                            {
                                koef[i]+=2-ubitovidov[2];

                                if (ij>2)
                                {
                                    if (pole[ij-3,ji]==7) koef[i]+=1-ubitovidov[3];
                                }
                                if (ij<9)
                                {
                                    if (pole[ij+1,ji]==7) koef[i]+=1-ubitovidov[3];
                                }
                            }
                        }


                    }
                }
                if (ij<9)
                {
                    if (pole[ij+1,ji]==7)
                    {
                        koef[i]+=3-ubitovidov[1];

                        if (ij<8)
                        {

                            if (pole[ij+2,ji]==7)
                            {
                                koef[i]+=2-ubitovidov[2];
                                if (ij<7)
                                {
                                    if (pole[ij+3,ji]==7) koef[i]+=1-ubitovidov[3];
                                }
                                if (ij>0)
                                {
                                    if (pole[ij-1,ji]==7) koef[i]+=1-ubitovidov[3];
                                }
                            }
                        }
                        if (ij>0)
                        {
                            if (pole[ij-1,ji]==7) koef[i]+=2-ubitovidov[2];
                        }
                    }

                }
                if (ji>0)
                {
                    if (pole[ij,ji-1]==7)
                    {
                        koef[i]+=3-ubitovidov[1];

                        if (ji>1)
                        {
                            if (pole[ij,ji-2]==7)
                            {
                                koef[i]+=2-ubitovidov[2];

                                if (ji>2)
                                {
                                    if (pole[ij,ji-3]==7) koef[i]+=1-ubitovidov[3];
                                }
                                if (ji<9)
                                {
                                    if (pole[ij,ji+1]==7) koef[i]+=1-ubitovidov[3];
                                }
                            }
                        }
                    }

                }
                if (ji<9)
                {
                    if (pole[ij,ji+1]==7)
                    {
                        koef[i]+=3-ubitovidov[1];

                        if (ji<8)
                        {
                            if (pole[ij,ji+2]==7)
                            {
                                koef[i]+=2-ubitovidov[2];

                                if (ji<7)
                                {
                                    if (pole[ij,ji+3]==7) koef[i]+=1-ubitovidov[3];
                                }
                                if (ji>0)
                                {
                                    if (pole[ij,ji-1]==7) koef[i]+=1-ubitovidov[3];
                                }
                            }
                        }
                        if (ji>0)
                        {
                            if (pole[ij,ji-1]==7) koef[i]+=2-ubitovidov[2];
                        }
                    }
                }







            }

        }
        public static bool bei(byte[,] pole,int put,decimal[] effect,int[] iji,int[] jij,int[] counthit,int[] hit,int[] miss,int[] whatkletki,byte[,] polevraga,int[] ones,int[] dios,int[] trias,int[] quatres,int[] ubitovidov,bool[] PopalDetect)
        {
            int[] neweffect = new int[100]; int count_kek = 0;
            if (put==1)
            {
                int[] koef = new int[100];
                pereschet(koef,pole,ubitovidov);
                decimal max = effect[0]; int maxIndex = 0;
                for (int i = 0;i<100;i++)
                {
                    if (max<effect[i]*koef[i])
                    {
                        max=effect[i]*koef[i];
                        maxIndex=i;
                    }
                }

                for (int i = 0;i<100;i++)
                {
                    if (max==effect[i]*koef[i])
                    {


                        neweffect[count_kek]=i;
                        count_kek++;
                    }
                }
                int ij = 0, ji = 0;

                Random x = new Random();
                if (count_kek!=1)
                    maxIndex=neweffect[x.Next(count_kek)];
                ij=maxIndex/10;
                ji=maxIndex-ij*10;
                if (perviy) { ij=x.Next(10); ji=x.Next(10); }
                fire(ij,ji,effect,counthit,put,maxIndex,hit,miss,whatkletki,pole,polevraga,ones,dios,trias,quatres,ubitovidov,PopalDetect);
                perviy=false;
            }
            if (put==2)
            {
                for (int i = 0;i<4;i++)
                {
                    if (jij[i]!=-2&&jij[i]!=-1&&iji[i]!=-2&&iji[i]!=-1)
                        if (pole[iji[i],jij[i]]==6||pole[iji[i],jij[i]]==9) effect[i]-=10;
                }

                int ijij = 0;
                int jiji = 0;
                for (int i = 0;i<10;i++)
                    for (int j = 0;j<10;j++)
                        if (pole[i,j]==5) { ijij=i; jiji=j; }
                int[] koef = new int[4] { 0,0,0,0 };

                if (ijij>0)
                {
                    if (pole[ijij-1,jiji]==7) koef[0]++;
                    if (ijij>1)
                    {
                        if (pole[ijij-2,jiji]==7) koef[0]++;
                        if (ijij>2)
                        {

                            if (pole[ijij-3,jiji]==7) koef[0]++;


                        }


                    }

                }
                if (jiji>0)
                {
                    if (pole[ijij,jiji-1]==7) koef[3]++;
                    if (jiji>1)
                    {
                        if (pole[ijij,jiji-2]==7) koef[3]++;
                        if (jiji>2)
                        {

                            if (pole[ijij,jiji-3]==7) koef[3]++;


                        }


                    }

                }
                if (ijij<9)
                {
                    if (pole[ijij+1,jiji]==7) koef[2]++;
                    if (ijij<8)
                    {
                        if (pole[ijij+2,jiji]==7) koef[2]++;
                        if (ijij<7)
                        {

                            if (pole[ijij+3,jiji]==7) koef[2]++;


                        }


                    }

                }
                if (jiji<9)
                {
                    if (pole[ijij,jiji+1]==7) koef[1]++;
                    if (jiji<8)
                    {
                        if (pole[ijij,jiji+2]==7) koef[1]++;
                        if (jiji<7)
                        {

                            if (pole[ijij,jiji+3]==7) koef[1]++;


                        }


                    }

                }



                count_kek=0;
                decimal max = effect[0]; int maxIndex = 0;
                for (int i = 0;i<4;i++)
                {
                    if (max<effect[i]*koef[i])
                    {
                        max=effect[i]*koef[i];
                        maxIndex=i;
                    }
                }
                for (int i = 0;i<4;i++)
                {
                    if (max==effect[i]*koef[i])
                    {


                        neweffect[count_kek]=i;
                        count_kek++;
                    }
                }


                Random x = new Random();
                if (count_kek!=1)
                    maxIndex=neweffect[x.Next(count_kek)];
                int ij = 0, ji = 0;
                ij=iji[maxIndex];
                ji=jij[maxIndex];
                int dopone = maxIndex;
                if (ij==-1||ij==-2)
                {
                    max=-10000;
                    for (int i = 0;i<4;i++)
                    {
                        if (max<effect[i]&&i!=dopone)
                        {
                            max=effect[i];
                            maxIndex=i;
                        }
                    }
                    ij=iji[maxIndex];
                    ji=jij[maxIndex];

                    int dopdio = maxIndex;
                    if (ij==-1||ij==-2)
                    {
                        max=-10000;
                        for (int i = 0;i<4;i++)
                        {
                            if (max<effect[i]&&i!=dopdio&&i!=dopone)
                            {
                                max=effect[i];
                                maxIndex=i;
                            }
                        }
                        ij=iji[maxIndex];
                        ji=jij[maxIndex];
                    }
                }
                fire(ij,ji,effect,counthit,put,maxIndex,hit,miss,whatkletki,pole,polevraga,ones,dios,trias,quatres,ubitovidov,PopalDetect);
            }
            if (put==3)
            {
                for (int i = 0;i<2;i++)
                {
                    if (jij[i]!=-2&&jij[i]!=-1&&iji[i]!=-2&&iji[i]!=-1)
                        if (pole[iji[i],jij[i]]==6||pole[iji[i],jij[i]]==9) effect[i]-=10;
                }

                int ijij = -4;
                int nach_i = 0;
                int nach_j = 0;
                int jiji = -4;
                bool vert = false;
                for (int i = 0;i<10;i++)
                    for (int j = 0;j<10;j++)
                        if (pole[i,j]==5)
                        {

                            if (jiji!=-4&&jiji+1==j) vert=false;
                            if (ijij!=-4&&ijij+1==j) vert=true;
                            ijij=i; jiji=j;
                            if (jiji==-4&&ijij==-4)
                            {
                                nach_i=i;
                                nach_j=j;
                            }
                        }
                int[] koef = new int[2] { 1,1 };
                if (counthit[0]==2)
                {
                    if (vert)
                    {
                        if (nach_i>0)
                        {
                            if (pole[nach_i-1,nach_j]==7) koef[0]++;
                            if (nach_i>1)
                            {
                                if (pole[nach_i-2,nach_j]==7) koef[0]++;
                            }
                        }
                        if (ijij<9)
                        {
                            if (pole[ijij+1,jiji]==7) koef[1]++;
                            if (ijij<8)
                            {
                                if (pole[ijij+2,jiji]==7) koef[1]++;
                            }
                        }

                    }
                    else
                    {
                        if (nach_j>0)
                        {
                            if (pole[nach_i,nach_j-1]==7) koef[1]++;
                            if (nach_j>1)
                            {
                                if (pole[nach_i,nach_j-2]==7) koef[1]++;
                            }
                        }
                        if (jiji<9)
                        {
                            if (pole[ijij,jiji+1]==7) koef[0]++;
                            if (jiji<8)
                            {
                                if (pole[ijij,jiji+2]==7) koef[0]++;
                            }
                        }



                    }
                }



                decimal max = effect[0]; int maxIndex = 0;
                for (int i = 0;i<2;i++)
                {
                    if (max<effect[i]*koef[i])
                    {
                        max=effect[i]*koef[i];
                        maxIndex=i;
                    }
                }
                for (int i = 0;i<2;i++)
                {
                    if (max==effect[i]*koef[i])
                    {


                        neweffect[count_kek]=i;
                        count_kek++;
                    }
                }


                Random x = new Random();
                if (count_kek!=1)
                    maxIndex=neweffect[x.Next(count_kek)];
                int ij = 0, ji = 0;
                ij=iji[maxIndex];
                ji=jij[maxIndex];
                int dopone = maxIndex;
                if (ij==-1||ij==-2)
                {
                    max=-10000;
                    for (int i = 0;i<4;i++)
                    {
                        if (max<effect[i]&&i!=dopone)
                        {
                            max=effect[i];
                            maxIndex=i;
                        }
                    }
                    ij=iji[maxIndex];
                    ji=jij[maxIndex];
                }
                fire(ij,ji,effect,counthit,put,maxIndex,hit,miss,whatkletki,pole,polevraga,ones,dios,trias,quatres,ubitovidov,PopalDetect);
            }

            count_kek=0;
            for (int i = 0;i<10;i++)
                for (int j = 0;j<10;j++)
                    if (pole[i,j]==4) count_kek++;
            if (count_kek==20) return false;
            else return true;
        }




        public static void fire(int ij,int ji,decimal[] effect,int[] counthit,int put,int maxIndex,int[] hit,int[] miss,int[] whatkletki,byte[,] pole,byte[,] polevraga,int[] ones,int[] dios,int[] trias,int[] quatres,int[] ubitovidov,bool[] popalDetect)
        {
            bool Popal = proverka(ij,ji,pole,hit,miss,polevraga,ones,dios,trias,quatres,ubitovidov);
            popalDetect[0]= Popal;
            if (Popal)
            {
                if (put==1)
                {
                    effect[maxIndex]=effect[maxIndex]+1m;
                }
                if (counthit[0]==1)
                {
                    effect[maxIndex]=effect[maxIndex]+1m;
                }
                if (counthit[0]==2) { effect[maxIndex]=effect[maxIndex]+1m; }
                if (counthit[0]==3) { effect[maxIndex]=effect[maxIndex]+1m; }


            }
            else
            {
                if (put==1) { effect[maxIndex]=effect[maxIndex]-1m; }
                if (counthit[0]==1) { effect[maxIndex]=effect[maxIndex]-1m; }
                if (counthit[0]==2) { effect[maxIndex]=effect[maxIndex]-1m; }
                if (counthit[0]==3) { effect[maxIndex]=effect[maxIndex]-1m; }
            }
            udalen(put,hit,miss,whatkletki,counthit,pole,effect,ubitovidov,ij,ji);
            dobavit(effect,put,hit,miss,whatkletki,counthit,pole);
        }
        public static bool proverka(int ij,int ji,byte[,] pole,int[] hit,int[] miss,byte[,] polevraga,int[] ones,int[] dios,int[] trias,int[] quatres,int[] ubitovidov)
        {

           // int whathesay = whatyousay(ij,ji,polevraga,ones,dios,trias,quatres);
             int whathesay=whatyousayHuman(ij,ji);
            bool popal = false;
            if (whathesay==1)//попал
            {
                popal=true;
                pole[ij,ji]=5;
            }
            if (whathesay==2)//убил
            {
                int countkor = 0;
                pole[ij,ji]=5;
                popal=true;
                for (int i = 0;i<10;i++)
                    for (int j = 0;j<10;j++)
                    {
                        if (pole[i,j]==5) { pole[i,j]=4; countkor++; }

                    }
                for (int i = 0;i<10;i++)
                    for (int j = 0;j<10;j++)
                    {
                        if (pole[i,j]==4) continue;
                        if (i<9)
                        {
                            if (pole[i+1,j]==4) pole[i,j]=9;
                            if (j<9) if (pole[i+1,j+1]==4) pole[i,j]=9;
                        }
                        if (i>0)
                        {
                            if (pole[i-1,j]==4) pole[i,j]=9;
                            if (j>0) if (pole[i-1,j-1]==4) pole[i,j]=9;
                        }
                        if (j<9)
                        {
                            if (pole[i,j+1]==4) pole[i,j]=9;
                            if (i>0) if (pole[i-1,j+1]==4) pole[i,j]=9;
                        }
                        if (j>0)
                        {
                            if (pole[i,j-1]==4) pole[i,j]=9;
                            if (i<9) if (pole[i+1,j-1]==4) pole[i,j]=9;
                        }






                    }
                if (countkor==1)
                {
                    ubitovidov[0]++;
                }
                if (countkor==2)
                {
                    ubitovidov[1]++;
                }
                if (countkor==3)
                {
                    ubitovidov[2]++;
                }
                if (countkor==4)
                {
                    ubitovidov[3]++;
                }
            }
            if (whathesay==3)//мимо
            {
                popal=false;
                pole[ij,ji]=6;
            }

            if (whathesay==4)
            {
                popal=false;
            }




            return popal;
        }
        public static int whatyousay(int ij,int ji,byte[,] polevraga,int[] ones,int[] dios,int[] trias,int[] quatres)
        {

            if (polevraga[ij,ji]==9) return 4;
            for (int i = 0;i<4;i++)
            {
                if (ij*10+ji==ones[i])
                {
                    polevraga[ij,ji]=9;
                    return 2;
                }
                if (ij*10+ji==quatres[i])
                {
                    polevraga[ij,ji]=9;
                    int iji = quatres[1]/10;
                    int jij = quatres[1]-iji*10;
                    int iji_dop = quatres[2]/10;
                    int jij_dop = quatres[2]-iji_dop*10;
                    int iji_dop_dop = quatres[3]/10;
                    int jij_dop_dop = quatres[3]-iji_dop_dop*10;
                    if (i==0)
                    {
                        if (polevraga[iji,jij]==9&&polevraga[iji_dop,jij_dop]==9&&polevraga[iji_dop_dop,jij_dop_dop]==9) return 2;
                        else return 1;
                    }
                    iji=quatres[0]/10;
                    jij=quatres[0]-iji*10;
                    if (i==1)
                    {
                        if (polevraga[iji,jij]==9&&polevraga[iji_dop,jij_dop]==9&&polevraga[iji_dop_dop,jij_dop_dop]==9) return 2;
                        else return 1;
                    }
                    iji_dop=quatres[1]/10;
                    jij_dop=quatres[1]-iji_dop*10;
                    if (i==2)
                    {
                        if (polevraga[iji,jij]==9&&polevraga[iji_dop,jij_dop]==9&&polevraga[iji_dop_dop,jij_dop_dop]==9) return 2;
                        else return 1;
                    }
                    iji_dop_dop=quatres[2]/10;
                    jij_dop_dop=quatres[2]-iji_dop_dop*10;
                    if (i==3)
                    {
                        if (polevraga[iji,jij]==9&&polevraga[iji_dop,jij_dop]==9&&polevraga[iji_dop_dop,jij_dop_dop]==9) return 2;
                        else return 1;
                    }
                }

            }
            for (int i = 0;i<6;i++)
            {
                if (ij*10+ji==dios[i])
                {
                    polevraga[ij,ji]=9;
                    int iji = dios[1]/10;
                    int jij = dios[1]-iji*10;
                    if (i==0&&polevraga[iji,jij]==9) return 2;
                    if (i==0&&polevraga[iji,jij]!=9) return 1;
                    //
                    iji=dios[0]/10;
                    jij=dios[0]-iji*10;
                    if (i==1&&polevraga[iji,jij]==9) return 2;
                    if (i==1&&polevraga[iji,jij]!=9) return 1;
                    //
                    iji=dios[2]/10;
                    jij=dios[2]-iji*10;
                    if (i==3&&polevraga[iji,jij]==9) return 2;
                    if (i==3&&polevraga[iji,jij]!=9) return 1;
                    //
                    iji=dios[3]/10;
                    jij=dios[3]-iji*10;
                    if (i==2&&polevraga[iji,jij]==9) return 2;
                    if (i==2&&polevraga[iji,jij]!=9) return 1;
                    //
                    iji=dios[4]/10;
                    jij=dios[4]-iji*10;
                    if (i==5&&polevraga[iji,jij]==9) return 2;
                    if (i==5&&polevraga[iji,jij]!=9) return 1;
                    //
                    iji=dios[5]/10;
                    jij=dios[5]-iji*10;
                    if (i==4&&polevraga[iji,jij]==9) return 2;
                    if (i==4&&polevraga[iji,jij]!=9) return 1;

                }
                if (ij*10+ji==trias[i])
                {
                    polevraga[ij,ji]=9;
                    int iji = trias[1]/10;
                    int jij = trias[1]-iji*10;
                    int iji_dop = trias[2]/10;
                    int jij_dop = trias[2]-iji_dop*10;
                    if (i==0)
                    {
                        if (polevraga[iji,jij]==9&&polevraga[iji_dop,jij_dop]==9) return 2;
                        else return 1;
                    }
                    iji=trias[0]/10;
                    jij=trias[0]-iji*10;
                    iji_dop=trias[2]/10;
                    jij_dop=trias[2]-iji_dop*10;
                    if (i==1)
                    {
                        if (polevraga[iji,jij]==9&&polevraga[iji_dop,jij_dop]==9) return 2;
                        else return 1;
                    }
                    iji=trias[1]/10;
                    jij=trias[1]-iji*10;
                    iji_dop=trias[0]/10;
                    jij_dop=trias[0]-iji_dop*10;
                    if (i==2)
                    {
                        if (polevraga[iji,jij]==9&&polevraga[iji_dop,jij_dop]==9) return 2;
                        else return 1;
                    }
                    iji=trias[4]/10;
                    jij=trias[4]-iji*10;
                    iji_dop=trias[5]/10;
                    jij_dop=trias[5]-iji_dop*10;
                    if (i==3)
                    {
                        if (polevraga[iji,jij]==9&&polevraga[iji_dop,jij_dop]==9) return 2;
                        else return 1;
                    }
                    iji=trias[3]/10;
                    jij=trias[3]-iji*10;
                    iji_dop=trias[5]/10;
                    jij_dop=trias[5]-iji_dop*10;
                    if (i==4)
                    {
                        if (polevraga[iji,jij]==9&&polevraga[iji_dop,jij_dop]==9) return 2;
                        else return 1;
                    }
                    iji=trias[4]/10;
                    jij=trias[4]-iji*10;
                    iji_dop=trias[3]/10;
                    jij_dop=trias[3]-iji_dop*10;
                    if (i==5)
                    {
                        if (polevraga[iji,jij]==9&&polevraga[iji_dop,jij_dop]==9) return 2;
                        else return 1;
                    }

                }

            }



            return 3;

        }
        public static int whatyousayHuman(int a,int b)
        {

            if (a==0) { Console.Write("A"); }
            if (a==1) { Console.Write("Б"); }
            if (a==2) { Console.Write("В"); }
            if (a==3) { Console.Write("Г"); }
            if (a==4) { Console.Write("Д"); }
            if (a==5) { Console.Write("Е"); }
            if (a==6) { Console.Write("Ж"); }
            if (a==7) { Console.Write("З"); }
            if (a==8) { Console.Write("И"); }
            if (a==9) { Console.Write("К "); }
            Console.WriteLine(b+1);
           string k;
            k=Console.ReadLine();
            if (k=="м"||k=="М")
                return 3;
            if (k=="п"||k=="П")
                return 1;
            if (k=="у"||k=="У")
                return 2;
            return 0;
        }

        static public void dob()
        {
            StreamWriter effects = new StreamWriter(@"D:\Games\e.txt",true);
            for (int i = 0;i<cicl;i++)
                effects.WriteLine(zapis[i]);
            cicl=0;
            effects.Close();
        }
        static public void dobavit(decimal[] effect,int put,int[] hit,int[] miss,int[] whatkletki,int[] counthit,byte[,] pole,bool VIVODI = false)
        {




            int hit_ = 0;
            int miss_ = 0;
            for (int i = 0;i<5;i++)
                for (int j = 0;j<5;j++)
                {
                    if (pole[i,j]==5||pole[i,j]==4) hit_++;
                    if (pole[i,j]==6) miss_++;
                }
            hit[0]=hit_;
            miss[0]=miss_;
            hit_=0;
            miss_=0;
            for (int i = 0;i<5;i++)
                for (int j = 5;j<10;j++)
                {
                    if (pole[i,j]==5||pole[i,j]==4) hit_++;
                    if (pole[i,j]==6) miss_++;
                }
            hit[1]=hit_;
            miss[1]=miss_;
            hit_=0;
            miss_=0;
            for (int i = 5;i<10;i++)
                for (int j = 5;j<10;j++)
                {
                    if (pole[i,j]==5||pole[i,j]==4) hit_++;
                    if (pole[i,j]==6) miss_++;
                }
            hit[2]=hit_;
            miss[2]=miss_;
            hit_=0;
            miss_=0;
            for (int i = 5;i<10;i++)
                for (int j = 0;j<5;j++)
                {
                    if (pole[i,j]==5||pole[i,j]==4) hit_++;
                    if (pole[i,j]==6) miss_++;
                }
            hit[3]=hit_;
            miss[3]=miss_;

        }
        static public void udalen(int put,int[] hit,int[] miss,int[] whatkletki,int[] counthit,byte[,] pole,decimal[] effect,int[] ubitovidov,int ij,int ji)
        {
            if (ubitovidov[0]==4&&ubitovidov[1]==3&&ubitovidov[2]==2&&ubitovidov[3]==1) ;
            else
            if (false &&put==1&&ubitovidov[1]==3&&ubitovidov[2]==2&&ubitovidov[3]==1)
            {

                zapis[cicl]="";
                int dop_i = 0;
                int counter = 0;
                int dop_j = 0;
                int b = ij*10+ji;
                for (int i = 0;i<100;i++)
                {
                    dop_i=i/10;
                    dop_j=i-dop_i*10;
                    
                    if (pole[dop_i,dop_j]==7||b==i)
                    {
                        zapis[cicl]+=i+"!";
                        counter++;
                    }
                }
                zapis[cicl]+="|";
                

                for (int m = 0;m<100;m++)
                {
                    dop_i=m/10;
                    dop_j=m-dop_i*10;
                    if (pole[dop_i,dop_j]==7 ||b==m)
                    {
                        zapis[cicl]+=effect[m]+"!";
                    }
                }
                

                cicl++;
            }
            




        }
        public static void dopudal()
        {
            bool udalili = false;
            FileStream dop = new FileStream(@"lol\e.txt",FileMode.Create);
            StreamReader Oeff = new StreamReader(@"D:\Games\e.txt");
            StreamWriter dopwr = new StreamWriter(dop);
            string lol;
            bool bilo = false;
            int UDALEIY = 0;
            while (!Oeff.EndOfStream)
            {
                bilo=false;
                try
                {
                    lol=Oeff.ReadLine();
                    for (int i = 0;i<cicl;i++)
                    {
                        string[] dopmas = zapis[i].Split('|');
                        dopmas[0]+="|";
                        if (lol.StartsWith(dopmas[0]))
                        {
                            UDALEIY++;
                            bilo=true;
                            udalili=true;
                        }
                    }
                    if (!bilo)
                    {
                        dopwr.WriteLine(lol);
                    }
                }
                catch (NullReferenceException) { }

            }
            if (UDALEIY>100)
            {


            }

            dopwr.Close();
            dop.Close();
            Oeff.Close();
            //     fEffect.Close();

            if (udalili)
            {


                dop0();
                dop1();
            }
        }
        static void dop0()
        {
            try
            {
                File.Delete(@"e.txt");
            }
            catch
            {
                Console.WriteLine("bot-delete");
                dop0();
            }
        }
        static void dop1()
        {
            try
            {
                File.Move(@"lol\e.txt",@"e.txt");
            }
            catch
            {
                Console.WriteLine("bot-move");
                dop1();
            }
        }
    }
}
