public class secim_siralama {
    
    public static void main(String[] args) {
        int[] dizi = {35, 12, 89, 1, 56,18,99,15,45,9};
       int uzunluk=10;
       int I=0;
       while(I<uzunluk-1){
       int minIndex=I;
       int j= I + 1;
       int Y;
      
       while(j < uzunluk){
        if (dizi[j]< dizi[minIndex]) {
            minIndex=j; 
        }
        j++;
        
       }
       Y=dizi[minIndex];
       dizi[minIndex]=dizi[I];
       dizi[I]=Y;
       I++;
        
        
    }
    for (int i = 0; i < uzunluk; i++) {
        System.out.println(dizi[i]);
    }
    }
}
/* 
for (int i = 0; i <=3; i++) {
    enkucuk = i;
    
    for (int j = i + 1; j <=4; j++) {
        if (dizi[j] < dizi[enkucuk]) {
            enkucuk = j;
            y = dizi[enkucuk];
            dizi[enkucuk] = dizi[i];
            dizi[i] = y;
        }
    }
    
   
}

for (int i = 0; i <=4; i++) {
    System.out.println(dizi[i]);
}*/