package deneme;
import javax.swing.*;
import java.awt.*;
import java.awt.event.KeyEvent;
import java.awt.event.KeyListener;
import java.util.ArrayList;
import java.util.Random;

public class LabirentOyunu extends JPanel implements KeyListener {

    private static final int GENISLIK = 800;
    private static final int YUKSEKLIK = 600;
    private static final int YEM_SAYISI = 20;
    private static final int ENGEL_SAYISI = 80;
    private static final int MAYIN_SAYISI = 30;
    private static final int OYUNCU_BOYUTU = 20;

    private ArrayList<Point> yemler;
    private ArrayList<Point> engeller;
    private ArrayList<Point> mayinlar;
    private Point cikis;
    private Point oyuncu;
    private int puan;
    private boolean oyunBitti;
    private int seviye;

    public LabirentOyunu() {
        setPreferredSize(new Dimension(GENISLIK, YUKSEKLIK));
        setFocusable(true);
        addKeyListener(this);

        baslat();
    }

    private void baslat() {
        Random r = new Random();
        yemler = new ArrayList<>();
        engeller = new ArrayList<>();
        mayinlar = new ArrayList<>();

        // Yemleri rastgele yerleştir
        for (int i = 0; i < YEM_SAYISI; i++) {
            yemler.add(new Point(r.nextInt(GENISLIK - 20) + 10, r.nextInt(YUKSEKLIK - 20) + 10));
        }

        // Engelleri rastgele yerleştir
        for (int i = 0; i < ENGEL_SAYISI; i++) {
            engeller.add(new Point(r.nextInt(GENISLIK - 20) + 10, r.nextInt(YUKSEKLIK - 20) + 10));
        }

        // Mayınları rastgele yerleştir
        for (int i = 0; i < MAYIN_SAYISI; i++) {
            mayinlar.add(new Point(r.nextInt(GENISLIK - 20) + 10, r.nextInt(YUKSEKLIK - 20) + 10));
        }

        // Çıkışı rastgele yerleştir
        cikis = new Point(r.nextInt(GENISLIK - 20) + 10, r.nextInt(YUKSEKLIK - 20) + 10);

        // Oyuncuyu rastgele yerleştir
        oyuncu = new Point(r.nextInt(GENISLIK - 20) + 10, r.nextInt(YUKSEKLIK - 20) + 10);

        puan = 0;
        oyunBitti = false;
        seviye = 1;
    }

    @Override
    protected void paintComponent(Graphics g) {
        super.paintComponent(g);

        // Arka planı temizle
        g.setColor(Color.WHITE);
        g.fillRect(0, 0, GENISLIK, YUKSEKLIK);

        // Yemleri çiz
        g.setColor(Color.BLUE);
        for (Point yem : yemler) {
            g.drawString(".", yem.x, yem.y);
        }

        // Engelleri çiz
        g.setColor(Color.BLACK);
        for (Point engel : engeller) {
            g.drawString("x", engel.x, engel.y);
        }

        // Mayınları çiz
        g.setColor(Color.RED);
        for (Point mayin : mayinlar) {
            g.drawString("m", mayin.x, mayin.y);
        }

        // Çıkışı çiz
        g.setColor(Color.GREEN);
        g.drawString("c", cikis.x, cikis.y);

        // Oyuncuyu çiz
        g.setColor(Color.ORANGE);
        g.drawString("o", oyuncu.x, oyuncu.y);

        // Puanı ve seviyeyi göster
        g.setColor(Color.BLACK);
        g.drawString("Puan: " + puan, 10, 20);
        g.drawString("Seviye: " + seviye, 10, 40);

        // Oyun bitti mesajı
        if (oyunBitti) {
            g.setColor(Color.RED);
            g.drawString("Oyun Bitti! Puan: " + puan, GENISLIK / 2 - 50, YUKSEKLIK / 2);
        }
    }

    @Override
    public void keyPressed(KeyEvent e) {
        if (oyunBitti) return;

        int keyCode = e.getKeyCode();
        int hareketMiktari = 10;

        Point yeniKonum = new Point(oyuncu);

        switch (keyCode) {
            case KeyEvent.VK_UP:
                yeniKonum.y -= hareketMiktari;
                break;
            case KeyEvent.VK_DOWN:
                yeniKonum.y += hareketMiktari;
                break;
            case KeyEvent.VK_LEFT:
                yeniKonum.x -= hareketMiktari;
                break;
            case KeyEvent.VK_RIGHT:
                yeniKonum.x += hareketMiktari;
                break;
        }

        // Oyuncunun ekran sınırlarını aşmasını engelle
        yeniKonum.x = Math.max(0, Math.min(GENISLIK - OYUNCU_BOYUTU, yeniKonum.x));
        yeniKonum.y = Math.max(0, Math.min(YUKSEKLIK - OYUNCU_BOYUTU, yeniKonum.y));

        // Engellerden geçme kontrolü
        boolean engelVar = false;
        for (Point engel : engeller) {
            if (yeniKonum.distance(engel) < OYUNCU_BOYUTU) {
                engelVar = true;
                break;
            }
        }

        // Mayın kontrolü
        for (Point mayin : mayinlar) {
            if (yeniKonum.distance(mayin) < OYUNCU_BOYUTU) {
                oyunBitti = true;
                repaint();
                return;
            }
        }

        // Yem toplama kontrolü
        for (int i = 0; i < yemler.size(); i++) {
            if (yeniKonum.distance(yemler.get(i)) < OYUNCU_BOYUTU) {
                yemler.remove(i);
                puan += 10;
                break;
            }
        }

        // Çıkış kontrolü
        if (yeniKonum.distance(cikis) < OYUNCU_BOYUTU) {
            seviye++;
            zorluguArtir();
            baslat();
        }

        // Oyuncuyu hareket ettir
        if (!engelVar) {
            oyuncu = yeniKonum;
        } else {
            oyunBitti = true;
        }

        repaint();
    }

    private void zorluguArtir() {
        // Yeni engeller ve mayınlar ekleyerek zorluğu artır
        Random r = new Random();
        for (int i = 0; i < 10; i++) {
            engeller.add(new Point(r.nextInt(GENISLIK - 20) + 10, r.nextInt(YUKSEKLIK - 20) + 10));
            mayinlar.add(new Point(r.nextInt(GENISLIK - 20) + 10, r.nextInt(YUKSEKLIK - 20) + 10));
        }
    }

    @Override
    public void keyReleased(KeyEvent e) {}

    @Override
    public void keyTyped(KeyEvent e) {}

    public static void main(String[] args) {
        JFrame frame = new JFrame("Labirent Oyunu");
        LabirentOyunu oyun = new LabirentOyunu();
        frame.add(oyun);
        frame.pack();
        frame.setDefaultCloseOperation(JFrame.EXIT_ON_CLOSE);
        frame.setVisible(true);
    }
}