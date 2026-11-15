package TANIMLAMA;

import java.util.*;

public class selection {

	public static void main(String[] args) {

		/*
		 * int [] A= {7,9,21,11,23,3}; int minA, N=A.length;
		 * 
		 * for(int i=0; i<=N-2; i++) { minA=i; for(int j=i+1; j<=N-1;
		 * j++)if(A[i]>A[j])minA=j;
		 * 
		 * if(i!=minA) { A[i]=A[i]+A[minA]; A[minA]=A[i]-A[minA]; A[i]=A[i]-A[minA]; } }
		 * for(int i=0; i<=N-1; i++)System.out.println(A[i]);
		 * 
		 */

		// bölme işlemi
		/*
		 * Scanner g=new Scanner(System.in); int bolunen,bolen,kalan,bolum;
		 * System.out.println("Bölünen Sayıyı Giriniz: "); bolen=g.nextInt();
		 * 
		 * System.out.println("Bölen Sayıyı Giriniz: "); bolunen=g.nextInt();
		 * 
		 * 
		 * bolum=bolen/bolunen; System.out.println("Sonuc: "+bolum);
		 * 
		 * kalan=bolen%bolunen; System.out.println("Kalan: "+kalan);
		 */

		// çarpım tablosu
		/*
		 * for(int i=0; i<=10; i++) {
		 * 
		 * for(int j=1; j<=10; j++) { i++; int sonuc=i*j;
		 * System.out.println(i+" kere "+j+"= "+sonuc);
		 * 
		 * } }
		 */

		/*
		 * int sonuc=0,fib=1; for(int i=0; i<=5; i++) {
		 * 
		 * int terim=fib+sonuc; sonuc=fib; fib=terim; int c=sonuc+fib;
		 * 
		 * System.out.println(sonuc+" + " +fib+" = "+c);
		 * 
		 * 
		 * }
		 */

		/*
		 * int n=10,ilkterim=0,ikinciterim=1;
		 * System.out.println("fibonacci dizisinden "+n+ " terim:"); for(int i=1; i<=10;
		 * i++) {
		 * 
		 * System.out.print(ilkterim+" ,"); int sonrakiterim=ilkterim+ikinciterim;
		 * ilkterim=ikinciterim; ikinciterim=sonrakiterim; }
		 */

		/*
		 * int cos,sin,hip,k,t; Scanner g=new Scanner(System.in);
		 * System.out.println(" cos bir Sayı Giriniz: "); cos=g.nextInt();
		 * 
		 * 
		 * System.out.println(" sin bir Sayı Giriniz: "); sin=g.nextInt();
		 * 
		 * 
		 * 
		 * 
		 * 
		 * 
		 * hip=(cos*cos)+(sin*sin);
		 * 
		 * cos=hip-(sin*sin); sin=hip-cos;
		 * 
		 * 
		 * 
		 * 
		 * System.out.println("hipotenüsün karesi:"+hip
		 * +" cosünüsün karesi:"+cos+" sinisün karesi:"+sin);
		 * 
		 */

		String[][] sehirler = new String[3][3];

		sehirler[0][0] = "Ordu";
		sehirler[0][1] = "Fatsa";
		sehirler[0][2] = "Ünye";
		sehirler[1][0] = "ankara";
		sehirler[1][1] = "konya";
		sehirler[1][2] = "gayseri";
		sehirler[2][0] = "istanblue";
		sehirler[2][1] = "bilecik";
		sehirler[2][2] = "bursa";
		for(int i=0;i<=2;i++) {
			System.out.println("------------------");
			for(int j=0; j<=2; j++) {
				System.out.println(sehirler[i][j]);
			}
		}
	
		

	}
}