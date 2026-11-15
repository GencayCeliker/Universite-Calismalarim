public class dizisirala {
    public static void main(String[] args) {
        int[] puan = {60,85,15,40,90,76,59,28,70,66};
        int c;
        System.out.println(" Sıralanmamış hali");
        for (int i = 0; i <=8; i++) {
            for (int j = i+1; j <=9; j++) {
                if (puan[i] < puan[j]) {
                    c= puan[i];
                    puan[i] = puan[j];
                    puan[j] = c;
                    
                }
            }
        }
        for (int i = 0; i <=9; i++) {
            System.out.println(i+". elemanı: "+puan[i]);
        }   
    }
}
