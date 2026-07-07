<?php
/**
 * Kahve Dükkanı Premium — Ana Şablon (index.php)
 * 
 * AYARLAR: CPT UI ve ACF ile tam uyumlu hale getirilmiştir.
 */

// --- AYARLAR ---
$wa_number = '905XXXXXXXXX';
$wa_message = rawurlencode('Merhaba, menünüzü inceledim, bilgi almak istiyorum.');
$wa_link = "https://wa.me/{$wa_number}?text={$wa_message}";

$shop_address_short = 'Bağdat Caddesi No: 123, Kadıköy, İstanbul';
$shop_phone_display = '+90 5XX XXX XX XX';
$shop_hours = 'Her gün 08:00 – 22:00';
$map_embed_src = 'https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d3011.0!2d29.0!3d40.99!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x0%3A0x0!2zNDDCsDU5JzI0LjAiTiAyOcKwMDAnMDAuMCJF!5e0!3m2!1str!2str!4v0000000000';

// CPT UI Slugları - Bunlar paneldeki tanımlarınla birebir aynı olmalı
$menu_post_type = 'kahve_menu'; 
$menu_taxonomy  = 'kahve_kategori'; // CPT UI'da oluşturduğun Taxonomy slug'ı

?><!DOCTYPE html>
<html <?php language_attributes(); ?>>
<head>
<meta charset="<?php bloginfo( 'charset' ); ?>">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="preconnect" href="https://fonts.googleapis.com">
<link rel="preconnect" href="https://fonts.gstatic.com" crossorigin>
<link href="https://fonts.googleapis.com/css2?family=Fraunces:ital,wght@0,400;0,600;1,400&family=Manrope:wght@400;600&family=JetBrains+Mono:wght@400;500&display=swap" rel="stylesheet">
<link rel="stylesheet" href="<?php echo esc_url( get_stylesheet_uri() ); ?>">
<?php wp_head(); ?>
</head>
<body <?php body_class(); ?>>

<header class="site-header" id="site-header">
  <div class="container">
    <p class="site-title site-branding">
      <a href="<?php echo esc_url( home_url( '/' ) ); ?>">
        <span class="mark">☕</span><?php bloginfo( 'name' ); ?>
      </a>
    </p>
    <nav class="main-navigation" id="main-nav">
      <ul>
        <li><a href="#hero">Anasayfa</a></li>
        <li><a href="#menu">Menü</a></li>
        <li><a href="#hakkimizda">Hakkımızda</a></li>
        <li><a href="#iletisim">İletişim</a></li>
      </ul>
    </nav>
    <button class="menu-toggle" id="menu-toggle"><span></span></button>
  </div>
</header>

<main id="content">

  <!-- HERO -->
  <section class="hero" id="hero">
    <div class="hero-ring"></div>
    <span class="steam s1"></span><span class="steam s2"></span><span class="steam s3"></span>
    <div class="container">
      <div class="hero-inner">
        <span class="eyebrow">Özenle kavrulmuş &middot; Günlük demlenmiş</span>
        <h1>Her yudumda <em>sadelik</em>,<br>her fincanda özen.</h1>
        <p class="lead">Tek köken çekirdeklerden özenle demlenen kahvelerimizi sizin için hazırlıyoruz.</p>
        <div class="hero-actions">
          <a class="btn btn-primary" href="#menu">Menüyü Gör</a>
          <a class="btn btn-ghost" href="<?php echo esc_url($wa_link); ?>" target="_blank">WhatsApp</a>
        </div>
      </div>
    </div>
  </section>

  <!-- MENÜ (KATEGORİZE EDİLMİŞ) -->
  <section class="section" id="menu">
    <div class="container">
      <div class="section-head">
        <span class="eyebrow">Menü</span>
        <h2>Kahve Çeşitlerimiz</h2>
        <p>Her gün taze kavrulan çekirdeklerle hazırlanan seçkimiz.</p>
      </div>

      <div class="menu-groups">
        <?php
        // 1. ADIM: Kategorileri çekiyoruz (Ör: Sıcak Kahveler, Soğuk Kahveler)
        $categories = get_terms( array(
            'taxonomy' => $menu_taxonomy,
            'hide_empty' => true,
        ) );

        if ( ! empty( $categories ) && ! is_wp_error( $categories ) ) :
            foreach ( $categories as $cat ) :
        ?>
            <div class="menu-group">
                <div class="menu-group-title"><?php echo esc_html( $cat->name ); ?></div>
                
                <?php
                // 2. ADIM: Her kategori için o kategoriye ait kahveleri çekiyoruz
                $menu_query = new WP_Query( array(
                    'post_type'      => $menu_post_type,
                    'posts_per_page' => -1,
                    'tax_query'      => array(
                        array(
                            'taxonomy' => $menu_taxonomy,
                            'field'    => 'term_id',
                            'terms'    => $cat->term_id,
                        ),
                    ),
                ) );

                if ( $menu_query->have_posts() ) :
                    while ( $menu_query->have_posts() ) : $menu_query->the_post();
                        // ACF Alanları
                        $fiyat = get_field('fiyat');
                        $desc  = get_field('kisa_aciklama');
                ?>
                    <div class="menu-item">
                        <div class="menu-item-row">
                            <span class="menu-item-name"><?php the_title(); ?></span>
                            <span class="menu-item-leader"></span>
                            <span class="menu-item-price"><?php echo esc_html($fiyat); ?>₺</span>
                        </div>
                        <?php if($desc): ?>
                            <p class="menu-item-desc"><?php echo esc_html($desc); ?></p>
                        <?php endif; ?>
                    </div>
                <?php
                    endwhile;
                endif;
                wp_reset_postdata();
                ?>
            </div>
        <?php
            endforeach;
        else:
            echo '<p>Lütfen CPT UI üzerinden bir kategori oluşturun ve kahveleri bu kategoriye atayın.</p>';
        endif;
        ?>
      </div>
    </div>
  </section>

  <!-- HAKKIMIZDA -->
  <section class="section section-alt" id="hakkimizda">
    <div class="container">
      <div class="about">
        <div class="about-figure">
          <img src="<?php echo get_stylesheet_directory_uri(); ?>/assets/hakkimizda.jpg" alt="Dükkan" onerror="this.style.backgroundColor='#3b2417'">
        </div>
        <div>
          <span class="eyebrow">Hikayemiz</span>
          <p class="about-quote">"Kahve bizim için bir <em>tören</em>."</p>
          <p class="about-text">Küçük bir köşede başladık; dürüst ve iyi kahve yapıyoruz.</p>
          <div class="about-stats">
            <div class="about-stat"><b>12+</b><span>Çeşit</span></div>
            <div class="about-stat"><b>2018</b><span>Kuruluş</span></div>
          </div>
        </div>
      </div>
    </div>
  </section>

  <!-- İLETİŞİM -->
  <section class="section" id="iletisim">
    <div class="container">
      <div class="contact-grid">
        <div class="contact-card">
          <h3>İletişim</h3>
          <div class="contact-detail"><strong>Adres</strong><?php echo esc_html($shop_address_short); ?></div>
          <div class="contact-detail"><strong>Çalışma</strong><?php echo esc_html($shop_hours); ?></div>
          <a class="whatsapp-btn" href="<?php echo esc_url($wa_link); ?>" target="_blank">WhatsApp'tan Yaz</a>
        </div>
        <div class="map-frame">
          <iframe src="<?php echo esc_url($map_embed_src); ?>" loading="lazy"></iframe>
        </div>
      </div>
    </div>
  </section>
</main>

<footer class="site-footer">
  <div class="container footer-inner">
    <p>&copy; <?php echo date('Y'); ?> <?php bloginfo('name'); ?></p>
  </div>
</footer>

<?php wp_footer(); ?>
<script>
// Header Scroll ve Mobil Menü JS
(function() {
  var header = document.getElementById('site-header');
  window.addEventListener('scroll', function() {
    header.classList.toggle('is-scrolled', window.scrollY > 50);
  });
  document.getElementById('menu-toggle').addEventListener('click', function() {
    document.getElementById('main-nav').classList.toggle('is-open');
  });
})();
</script>
</body>
</html>